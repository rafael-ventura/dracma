using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Dracma.Wallet.Data;

// Usada só pelo dotnet ef em design-time (migrations). Nunca roda em produção.
public class WalletDbContextFactory : IDesignTimeDbContextFactory<WalletDbContext>
{
    public WalletDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<WalletDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=walletdb;User Id=sa;Password=Dracma!2026;TrustServerCertificate=True")
            .Options;
        return new WalletDbContext(options);
    }
}
