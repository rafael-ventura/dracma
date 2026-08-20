namespace Dracma.Contracts.Events;

public record AuctionReserved(Guid CorrelationId, Guid BidId, Guid ReservationId);
public record AuctionUnavailable(Guid CorrelationId, Guid BidId, string Reason, int Remaining);
public record ItemTransferred(Guid CorrelationId, Guid BidId, Guid ReservationId);
public record TransferFailed(Guid CorrelationId, Guid BidId, string Reason);
public record AuctionReleased(Guid CorrelationId, Guid BidId, Guid ReservationId);
