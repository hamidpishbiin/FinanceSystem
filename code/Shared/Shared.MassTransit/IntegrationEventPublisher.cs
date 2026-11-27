using MassTransit;
using Shared.Core.Messaging;

namespace Shared.MassTransit;

public class IntegrationEventPublisher(IBus bus) : IIntegrationEventPublisher
{
    public Task PublishAsync<TMessage>(TMessage message, Guid messageId, CancellationToken cancellationToken)
    {
        return bus.Publish(message!, context => context.MessageId = messageId, cancellationToken);
    }
}
