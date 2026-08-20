namespace Dracma.Contracts.Events;

public record FundsHeld(Guid CorrelationId, Guid OrderId, Guid HoldId, int Amount);
public record FundsRejected(Guid CorrelationId, Guid OrderId, string Reason, int Available);
public record FundsCaptured(Guid CorrelationId, Guid OrderId, Guid TransactionId);
public record FundsCaptureFailed(Guid CorrelationId, Guid OrderId, string Reason);
public record FundsReleased(Guid CorrelationId, Guid OrderId, Guid HoldId);
public record FundsRefunded(Guid CorrelationId, Guid OrderId, Guid TransactionId);
