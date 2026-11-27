namespace Shared.Core.Messaging;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<TMessage>(TMessage message, Guid messageId, CancellationToken cancellationToken);
}
