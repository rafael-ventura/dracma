namespace Dracma.Contracts.Commands;

public record HoldFunds(
    Guid   CorrelationId,
    Guid   OrderId,
    Guid   AccountId,
    int    Amount,
    string? ChaosDirective = null);

public record CaptureFunds(
    Guid CorrelationId,
    Guid OrderId,
    Guid HoldId,
    string? ChaosDirective = null);

public record ReleaseFunds(
    Guid   CorrelationId,
    Guid   OrderId,
    Guid   HoldId,
    string Reason);

public record RefundFunds(
    Guid   CorrelationId,
    Guid   OrderId,
    Guid   TransactionId,
    string Reason);
