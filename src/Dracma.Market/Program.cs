using Dracma.Market.Data;
using Dracma.Market.Domain;
using Dracma.Market.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddDbContext<MarketDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("marketdb")));

builder.Services.AddScoped<AuctionService>();

var rabbitConnectionString = builder.Configuration.GetConnectionString("rabbitmq")
    ?? throw new InvalidOperationException("Connection string 'rabbitmq' not configured");

builder.Services.AddMassTransit(x =>
{
    x.AddConsumers(typeof(Program).Assembly);

    x.AddEntityFrameworkOutbox<MarketDbContext>(o =>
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
    var db = scope.ServiceProvider.GetRequiredService<MarketDbContext>();
    await db.Database.MigrateAsync();
    await SeedAsync(db);
}

app.MapGet("/api/market/auctions", async (MarketDbContext db, CancellationToken ct) =>
{
    var auctions = await db.Auctions.Where(a => a.IsActive).ToListAsync(ct);
    return Results.Ok(auctions);
});

app.MapGet("/api/market/auctions/{auctionId:guid}", async (Guid auctionId, AuctionService auctions, MarketDbContext db, CancellationToken ct) =>
{
    var auction = await db.Auctions.FirstOrDefaultAsync(a => a.Id == auctionId, ct);
    if (auction is null) return Results.NotFound();

    var available = await auctions.GetAvailableStockAsync(auctionId, ct);
    return Results.Ok(new { auction.Id, auction.ItemName, auction.Description, available });
});

app.MapDefaultEndpoints();
app.Run();

static async Task SeedAsync(MarketDbContext db)
{
    if (await db.Auctions.AnyAsync()) return;

    db.Auctions.AddRange(
        new Auction { Id = Guid.NewGuid(), ItemName = "Espada Rúnica", Description = "Lâmina gravada com runas antigas.", Stock = 1 },
        new Auction { Id = Guid.NewGuid(), ItemName = "Elmo do Cerco", Description = "Forjado nas guerras do norte.", Stock = 1 },
        new Auction { Id = Guid.NewGuid(), ItemName = "Poção de Vigor", Description = "Restaura vitalidade em combate.", Stock = 5 });

    await db.SaveChangesAsync();
}
