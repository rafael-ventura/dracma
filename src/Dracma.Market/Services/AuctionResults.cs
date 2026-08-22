namespace Dracma.Market.Services;

public readonly record struct ReserveResult(bool Success, Guid ReservationId, int Remaining)
{
    public static ReserveResult Ok(Guid reservationId) => new(true, reservationId, 0);
    public static ReserveResult Rejected(int remaining) => new(false, Guid.Empty, remaining);
}

public readonly record struct TransferResult(bool Success, string? FailureReason)
{
    public static TransferResult Ok() => new(true, null);
    public static TransferResult Failed(string reason) => new(false, reason);
}
