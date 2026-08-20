using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Dracma.Gateway.Data;

// Usada só pelo dotnet ef em design-time (migrations). Nunca roda em produção.
public class GatewayDbContextFactory : IDesignTimeDbContextFactory<GatewayDbContext>
{
    public GatewayDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GatewayDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=authdb;User Id=sa;Password=Dracma!2026;TrustServerCertificate=True")
            .Options;
        return new GatewayDbContext(options);
    }
}
