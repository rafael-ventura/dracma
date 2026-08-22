using Dracma.Market.Domain;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Dracma.Market.Data;

public class MarketDbContext(DbContextOptions<MarketDbContext> options) : DbContext(options)
{
    public DbSet<Auction>     Auctions     => Set<Auction>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Auction>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.ItemName).HasMaxLength(200);
            e.Property(a => a.Description).HasMaxLength(1000);
        });

        model.Entity<Reservation>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasIndex(r => r.AuctionId);
            e.HasIndex(r => r.BidId);
            e.Property(r => r.ReleaseReason).HasMaxLength(200);
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(10);
        });

        // Tabelas do outbox transacional do MassTransit (inbox/outbox ficam no mesmo
        // banco e na mesma transação do EF — publish só sai depois do commit).
        model.AddInboxStateEntity();
        model.AddOutboxMessageEntity();
        model.AddOutboxStateEntity();
    }
}
