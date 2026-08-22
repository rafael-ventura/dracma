using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Dracma.Market.Data;

// Usada só pelo dotnet ef em design-time (migrations). Nunca roda em produção.
public class MarketDbContextFactory : IDesignTimeDbContextFactory<MarketDbContext>
{
    public MarketDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MarketDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=marketdb;User Id=sa;Password=Dracma!2026;TrustServerCertificate=True")
            .Options;
        return new MarketDbContext(options);
    }
}
