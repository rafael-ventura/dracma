namespace Dracma.Contracts.Commands;

public record HoldFunds(
    Guid   CorrelationId,
    Guid   BidId,
    Guid   AccountId,
    int    Amount,
    string? ChaosDirective = null);

public record CaptureFunds(
    Guid CorrelationId,
    Guid BidId,
    Guid HoldId,
    string? ChaosDirective = null);

public record ReleaseFunds(
    Guid   CorrelationId,
    Guid   BidId,
    Guid   HoldId,
    string Reason);

public record RefundFunds(
    Guid   CorrelationId,
    Guid   BidId,
    Guid   TransactionId,
    string Reason);
