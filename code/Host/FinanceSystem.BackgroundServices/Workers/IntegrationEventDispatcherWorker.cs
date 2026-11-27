using FinanceSystem.Domain.Contract;
using Microsoft.Extensions.Options;
using Shared.Core;

namespace FinanceSystem.BackgroundServices.Workers;

public class IntegrationEventDispatcherWorker(
    IServiceScopeFactory scopeFactory,
    ILoggerService logger,
    IOptions<EventDispatcherOptions> options) : BackgroundService
{
    private readonly EventDispatcherOptions _options = options.Value;

    override protected async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = scopeFactory.CreateScope();

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var repository = scope.ServiceProvider.GetRequiredService<IDomainEventRepository>();

        var domainEvents = await repository.GetPendingAsync(_options.BatchSize, TimeSpan.FromMinutes(_options.LockDurationInMinutes), stoppingToken);

        foreach (var domainEvent in domainEvents)
        {
            try
            {
                // Publish to MassTransit.
                // Should write the above part such that any message broker can easily be replaced
                // by the current broker.
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error publishing event {EventId} to broker.", domainEvent.EventId);
                continue;
            }

            domainEvent.MarkDispatched();

            await unitOfWork.SaveChangesAsync();
        }
    }
}
