using Dracma.Shared;
using Dracma.Wallet.Data;
using Dracma.Wallet.Domain;
using Dracma.Wallet.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddDbContext<WalletDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("walletdb")));

builder.Services.AddScoped<LedgerService>();

var rabbitConnectionString = builder.Configuration.GetConnectionString("rabbitmq")
    ?? throw new InvalidOperationException("Connection string 'rabbitmq' not configured");

builder.Services.AddMassTransit(x =>
{
    x.AddConsumers(typeof(Program).Assembly);

    x.AddEntityFrameworkOutbox<WalletDbContext>(o =>
    {
        o.UseSqlServer();
        o.UseBusOutbox();
    });

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(new Uri(rabbitConnectionString));
        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// Migrate + seed on startup in dev
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<WalletDbContext>();
    await db.Database.MigrateAsync();
    await SeedAsync(db);
}

app.MapGet("/api/wallet/balance/{accountId:guid}", async (Guid accountId, LedgerService ledger, CancellationToken ct) =>
{
    var available = await ledger.GetAvailableBalanceAsync(accountId, ct);
    return Results.Ok(new { accountId, available });
});

app.MapDefaultEndpoints();
app.Run();

static async Task SeedAsync(WalletDbContext db)
{
    if (await db.Accounts.AnyAsync()) return;

    db.Accounts.AddRange(
        new Account { Id = WellKnownAccounts.Mint, Name = "MINT", IsSystem = true },
        new Account { Id = WellKnownAccounts.HouseRevenue, Name = "HOUSE_REVENUE", IsSystem = true },
        new Account { Id = WellKnownAccounts.Rafa, Name = "rafa", IsSystem = false },
        new Account { Id = WellKnownAccounts.Leiloeiro, Name = "leiloeiro", IsSystem = false });

    var now = DateTime.UtcNow;

    // Cada jogador começa com 500 dracmas, cunhados a partir do MINT — double-entry
    // desde o primeiro lançamento: débito no MINT, crédito no jogador. Uma TransactionId
    // por jogador, para não conflatar duas cunhagens logicamente separadas numa só.
    foreach (var (accountId, playerName) in new[] { (WellKnownAccounts.Rafa, "rafa"), (WellKnownAccounts.Leiloeiro, "leiloeiro") })
    {
        var transactionId = Guid.NewGuid();
        db.LedgerEntries.AddRange(
            new LedgerEntry
            {
                Id = Guid.NewGuid(), TransactionId = transactionId, AccountId = WellKnownAccounts.Mint,
                Amount = 500, Direction = LedgerDirection.Debit, Reason = $"Cunhagem inicial para {playerName}", CreatedAtUtc = now,
            },
            new LedgerEntry
            {
                Id = Guid.NewGuid(), TransactionId = transactionId, AccountId = accountId,
                Amount = 500, Direction = LedgerDirection.Credit, Reason = $"Cunhagem inicial para {playerName}", CreatedAtUtc = now,
            });
    }

    await db.SaveChangesAsync();
}
