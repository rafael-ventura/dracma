namespace Dracma.Wallet.Domain;

public enum HoldStatus { Active, Captured, Released }

// Uma promessa de movimento. Nunca entra no ledger — liberar um hold não deixa rastro,
// só muda o Status (compensação sem rastro, ao contrário do estorno de captura).
public class Hold
{
    public Guid       Id             { get; set; }
    public Guid       BidId          { get; set; }
    public Guid       AccountId      { get; set; }
    public int        Amount         { get; set; }
    public HoldStatus Status         { get; set; }
    public string?    ReleaseReason  { get; set; }
    public DateTime   CreatedAtUtc   { get; set; }
    public DateTime?  ResolvedAtUtc  { get; set; }
}
