namespace Dracma.Contracts.Events;

public record StockReserved(Guid CorrelationId, Guid OrderId, Guid ReservationId);
public record StockUnavailable(Guid CorrelationId, Guid OrderId, string Reason, int Remaining);
public record ItemDelivered(Guid CorrelationId, Guid OrderId, Guid ReservationId);
public record DeliveryFailed(Guid CorrelationId, Guid OrderId, string Reason);
public record StockReleased(Guid CorrelationId, Guid OrderId, Guid ReservationId);
