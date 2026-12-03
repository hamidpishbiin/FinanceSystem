using FinanceSystem.Domain.Contract.Exceptions;
using Shared.Core.Exceptions;

namespace FinanceSystem.Domain.Contract;

public class DomainEventModel
{
    public Guid EventId { get; private set; }
    public DateTime HappenDateTime { get; private set; }
    public DispatchState DispatchState { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public DateTime? DispatchedAtUtc { get; private set; }
    public string EntityName { get; private set; }
    public string EventType { get; private set; }
    public string EventBody { get; private set; }
    public int RetryCount { get; private set; }
    public DateTime? NextRetryAt { get; private set; }

    private DomainEventModel(){}

    private DomainEventModel(
        Guid eventId,
        DateTime happenDateTime,
        DispatchState dispatchState,
        string entityName,
        string eventType,
        string eventBody)
    {
        Guard<InvalidEventIdException>.IsTrue(eventId == Guid.Empty);
        Guard<InvalidHappenDateTimeException>.AgainstNull(happenDateTime);
        Guard<InvalidEventStateException>.IsFalse(Enum.IsDefined(dispatchState));
        Guard<InvalidEntityNameException>.AgainstNullOrEmpty(entityName);
        Guard<InvalidEventTypeException>.AgainstNullOrEmpty(eventType);
        Guard<InvalidEventBodyException>.AgainstNullOrEmpty(eventBody);

        EventId = eventId;
        HappenDateTime = happenDateTime;
        DispatchState = dispatchState;
        EntityName = entityName;
        EventType = eventType;
        EventBody = eventBody;
        LockedUntil = null;
        DispatchedAtUtc = null;
        RetryCount = 0;
        NextRetryAt = null;
    }

    public static DomainEventModel Create(
        Guid eventId,
        DateTime happenDateTime,
        string entityName,
        string eventType,
        string eventBody)
    {
        return new DomainEventModel(
            eventId,
            happenDateTime,
            DispatchState.Pending,
            entityName,
            eventType,
            eventBody);
    }

    public void MarkDispatched()
    {
        SetState(DispatchState.Dispatched);

        DispatchedAtUtc = DateTime.UtcNow;
    }

    public void MarkFailed()
    {
        SetState(DispatchState.Failed);
    }

    private void SetState(DispatchState newState)
    {
        var isValidToChangeState = DispatchState switch
        {
            DispatchState.Pending => newState is DispatchState.InProgress,
            DispatchState.InProgress => newState is DispatchState.Dispatched or DispatchState.Failed,
            DispatchState.Dispatched => false,
            DispatchState.Failed => false,
            _ => throw new InvalidOperationException($"DispatchState {newState} is not valid")
        };

        Guard<InvalidEventStateException>.IsFalse(isValidToChangeState);

        DispatchState = newState;
    }
}
