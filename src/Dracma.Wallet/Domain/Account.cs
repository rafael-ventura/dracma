namespace Dracma.Wallet.Domain;

public class Account
{
    public Guid   Id       { get; set; }
    public string Name     { get; set; } = null!;
    public bool   IsSystem { get; set; }
}
