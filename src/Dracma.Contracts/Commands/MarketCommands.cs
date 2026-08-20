namespace Dracma.Contracts.Commands;

public record ReserveAuction(
    Guid   CorrelationId,
    Guid   BidId,
    Guid   AuctionId,
    int    Quantity,
    string? ChaosDirective = null);

public record ConfirmTransfer(
    Guid CorrelationId,
    Guid BidId,
    Guid ReservationId,
    string? ChaosDirective = null);

public record ReleaseAuction(
    Guid   CorrelationId,
    Guid   BidId,
    Guid   ReservationId,
    string Reason);
