namespace Dracma.Contracts.Events;

public record OrderSubmitted(
    Guid   CorrelationId,
    Guid   OrderId,
    Guid   PlayerId,
    Guid   AccountId,
    Guid   ItemId,
    string ItemName,
    int    Amount,
    string? ChaosDirective = null);

public record OrderStateChanged(
    Guid            CorrelationId,
    Guid            OrderId,
    Guid            PlayerId,
    string          PreviousState,
    string          CurrentState,
    string?         Reason,
    DateTimeOffset  At);
