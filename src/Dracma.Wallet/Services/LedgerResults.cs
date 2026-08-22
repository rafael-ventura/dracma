namespace Dracma.Wallet.Services;

public readonly record struct HoldResult(bool Success, Guid HoldId, int Available)
{
    public static HoldResult Ok(Guid holdId) => new(true, holdId, 0);
    public static HoldResult Rejected(int available) => new(false, Guid.Empty, available);
}

public readonly record struct CaptureResult(bool Success, Guid TransactionId, string? FailureReason)
{
    public static CaptureResult Ok(Guid transactionId) => new(true, transactionId, null);
    public static CaptureResult Failed(string reason) => new(false, Guid.Empty, reason);
}
