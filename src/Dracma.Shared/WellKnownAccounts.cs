namespace Dracma.Shared;

// GUIDs fixos de demo — permitem que Gateway (dono do Player) e Wallet (dono do Account)
// concordem sobre quem é quem sem nunca fazer JOIN cross-database.
public static class WellKnownAccounts
{
    public static readonly Guid Mint         = Guid.Parse("00000000-0000-0000-0000-000000000001");
    public static readonly Guid HouseRevenue = Guid.Parse("00000000-0000-0000-0000-000000000002");
    public static readonly Guid Rafa         = Guid.Parse("aaaa0000-0000-0000-0000-000000000001");
    public static readonly Guid Leiloeiro    = Guid.Parse("aaaa0000-0000-0000-0000-000000000002");
}
