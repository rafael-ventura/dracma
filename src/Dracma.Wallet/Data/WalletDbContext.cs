using Dracma.Wallet.Domain;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Dracma.Wallet.Data;

public class WalletDbContext(DbContextOptions<WalletDbContext> options) : DbContext(options)
{
    public DbSet<Account>     Accounts     => Set<Account>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<Hold>        Holds        => Set<Hold>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Account>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Name).HasMaxLength(100);
        });

        model.Entity<LedgerEntry>(e =>
        {
            e.HasKey(l => l.Id);
            e.HasIndex(l => l.AccountId);
            e.HasIndex(l => l.TransactionId);
            e.Property(l => l.Reason).HasMaxLength(200);
            e.Property(l => l.Direction).HasConversion<string>().HasMaxLength(10);
        });

        model.Entity<Hold>(e =>
        {
            e.HasKey(h => h.Id);
            e.HasIndex(h => h.AccountId);
            e.HasIndex(h => h.BidId);
            e.Property(h => h.ReleaseReason).HasMaxLength(200);
            e.Property(h => h.Status).HasConversion<string>().HasMaxLength(10);
        });

        // Tabelas do outbox transacional do MassTransit (inbox/outbox ficam no mesmo
        // banco e na mesma transação do EF — publish só sai depois do commit).
        model.AddInboxStateEntity();
        model.AddOutboxMessageEntity();
        model.AddOutboxStateEntity();
    }
}
