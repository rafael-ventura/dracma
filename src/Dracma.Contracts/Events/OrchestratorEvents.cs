namespace Dracma.Contracts.Events;

public record BidPlaced(
    Guid   CorrelationId,
    Guid   BidId,
    Guid   PlayerId,
    Guid   AccountId,
    Guid   AuctionId,
    string ItemName,
    int    Amount,
    string? ChaosDirective = null);

public record BidStateChanged(
    Guid            CorrelationId,
    Guid            BidId,
    Guid            PlayerId,
    string          PreviousState,
    string          CurrentState,
    string?         Reason,
    DateTimeOffset  At);
