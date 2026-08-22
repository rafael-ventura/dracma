namespace Dracma.Wallet.Domain;

public enum LedgerDirection { Debit, Credit }

// Um movimento real. Uma vez criado, nunca é apagado ou alterado — estorno cria
// linhas novas no sentido inverso, com um TransactionId novo (ver LedgerService.RefundFundsAsync).
public class LedgerEntry
{
    public Guid            Id            { get; set; }
    public Guid            TransactionId { get; set; }
    public Guid            AccountId     { get; set; }
    public int             Amount        { get; set; }
    public LedgerDirection Direction     { get; set; }
    public Guid?           BidId         { get; set; }
    public string          Reason        { get; set; } = null!;
    public DateTime        CreatedAtUtc  { get; set; }
}
