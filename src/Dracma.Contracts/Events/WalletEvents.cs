namespace Dracma.Contracts.Events;

public record FundsHeld(Guid CorrelationId, Guid BidId, Guid HoldId, int Amount);
public record FundsRejected(Guid CorrelationId, Guid BidId, string Reason, int Available);
public record FundsCaptured(Guid CorrelationId, Guid BidId, Guid TransactionId);
public record FundsCaptureFailed(Guid CorrelationId, Guid BidId, string Reason);
public record FundsReleased(Guid CorrelationId, Guid BidId, Guid HoldId);
public record FundsRefunded(Guid CorrelationId, Guid BidId, Guid TransactionId);
