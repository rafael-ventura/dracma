namespace Dracma.Contracts.Commands;

public record ReserveStock(
    Guid   CorrelationId,
    Guid   OrderId,
    Guid   ItemId,
    int    Quantity,
    string? ChaosDirective = null);

public record ConfirmDelivery(
    Guid CorrelationId,
    Guid OrderId,
    Guid ReservationId,
    string? ChaosDirective = null);

public record ReleaseStock(
    Guid   CorrelationId,
    Guid   OrderId,
    Guid   ReservationId,
    string Reason);
