using System.Text.Json;
using FinanceSystem.BackgroundServices.Exceptions;
using FinanceSystem.BackgroundServices.Messaging.Bills;
using FinanceSystem.BackgroundServices.Messaging.Payments;
using FinanceSystem.BackgroundServices.Options;
using FinanceSystem.BackgroundServices.Outbox;
using MassTransit;
using Microsoft.Extensions.Options;
using Shared.Core;

namespace FinanceSystem.BackgroundServices.Workers;

public class IntegrationEventDispatcherWorker(
    OutboxRepository repository,
    ILoggerService logger,
    IOptions<EventDispatcherOptions> options,
    IBus bus) : BackgroundService
{
    override protected async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (true)
        {
            try
            {
                var domainEvents = await repository.GetPendingAsync(options.Value.BatchSize, TimeSpan.FromMinutes(options.Value.LockDurationInMinutes), stoppingToken);

                foreach (var domainEvent in domainEvents)
                {
                    try
                    {
                        await PublishAsync(domainEvent, stoppingToken);
                    }
                    catch (Exception ex) when (ex is PermanentDispatchException or JsonException)
                    {
                        logger.Error(ex, "Permanent Error on publishing event {EventId}.", domainEvent.EventId);

                        await repository.MarkFailedAsync(domainEvent.EventId, stoppingToken);

                        continue;
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex, "Error publishing event {EventId}. Scheduling for retry...", domainEvent.EventId);

                        await repository.ScheduleRetryAsync(
                            domainEvent.EventId,
                            options.Value.MaxRetryCount,
                            TimeSpan.FromSeconds(options.Value.RetryBaseDelayInSeconds),
                            TimeSpan.FromSeconds(options.Value.RetryMaxDelayInSeconds),
                            stoppingToken);

                        continue;
                    }

                    await repository.MarkDispatchedAsync(domainEvent.EventId, stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.Error(ex, "Outbox dispatch tick failed; retrying on next tick.");
            }
        }
    }

    private async Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        switch (message.EventType)
        {
            case "PaymentCreated":
                await bus.Publish(PaymentMessageMapper.ToPaymentCreated(message), cancellationToken);
                break;
            case "PaymentFailed":
                await bus.Publish(PaymentMessageMapper.ToPaymentFailed(message), cancellationToken);
                break;
            case "PaymentReversed":
                await bus.Publish(PaymentMessageMapper.ToPaymentReversed(message), cancellationToken);
                break;
            case "PaymentSucceeded":
                await bus.Publish(PaymentMessageMapper.ToPaymentSucceeded(message), cancellationToken);
                break;
            case "PaymentTokenRequestFailed":
                await bus.Publish(PaymentMessageMapper.ToPaymentTokenRequestFailed(message), cancellationToken);
                break;
            case "PspTokenReceived":
                await bus.Publish(PaymentMessageMapper.ToPspTokenReceived(message), cancellationToken);
                break;
            case "BillCreated":
                await bus.Publish(BillMessageMapper.ToBillCreated(message), cancellationToken);
                break;
            default:
                throw new PermanentDispatchException($"Unknown event type '{message.EventType}'");
        }
    }
}
