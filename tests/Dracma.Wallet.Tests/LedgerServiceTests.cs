using Dracma.Wallet.Data;
using Dracma.Wallet.Domain;
using Dracma.Wallet.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dracma.Wallet.Tests;

public class LedgerServiceTests
{
    private static WalletDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<WalletDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new WalletDbContext(options);
    }

    private static async Task<Guid> SeedFundedAccountAsync(WalletDbContext db, int amount)
    {
        var accountId = Guid.NewGuid();
        db.LedgerEntries.Add(new LedgerEntry
        {
            Id = Guid.NewGuid(), TransactionId = Guid.NewGuid(), AccountId = accountId,
            Amount = amount, Direction = LedgerDirection.Credit, Reason = "seed", CreatedAtUtc = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();
        return accountId;
    }

    [Fact]
    public async Task Toda_transacao_tem_debitos_iguais_a_creditos()
    {
        await using var db = NewContext();
        var ledger = new LedgerService(db);
        var buyer = await SeedFundedAccountAsync(db, 500);

        var hold = await ledger.HoldFundsAsync(buyer, Guid.NewGuid(), 200);
        var capture = await ledger.CaptureFundsAsync(hold.HoldId);

        var legs = await db.LedgerEntries.Where(l => l.TransactionId == capture.TransactionId).ToListAsync();
        var debits = legs.Where(l => l.Direction == LedgerDirection.Debit).Sum(l => l.Amount);
        var credits = legs.Where(l => l.Direction == LedgerDirection.Credit).Sum(l => l.Amount);

        debits.Should().Be(credits);
    }

    [Fact]
    public async Task Saldo_disponivel_desconta_holds_ativos()
    {
        await using var db = NewContext();
        var ledger = new LedgerService(db);
        var buyer = await SeedFundedAccountAsync(db, 500);

        await ledger.HoldFundsAsync(buyer, Guid.NewGuid(), 300);

        var available = await ledger.GetAvailableBalanceAsync(buyer);
        available.Should().Be(200);
    }

    [Fact]
    public async Task Estorno_cria_lancamentos_novos_e_nao_apaga_os_originais()
    {
        await using var db = NewContext();
        var ledger = new LedgerService(db);
        var buyer = await SeedFundedAccountAsync(db, 500);

        var hold = await ledger.HoldFundsAsync(buyer, Guid.NewGuid(), 200);
        var capture = await ledger.CaptureFundsAsync(hold.HoldId);
        var refundTransactionId = await ledger.RefundFundsAsync(capture.TransactionId, "leilão cancelado");

        var originalLegs = await db.LedgerEntries.Where(l => l.TransactionId == capture.TransactionId).ToListAsync();
        var refundLegs = await db.LedgerEntries.Where(l => l.TransactionId == refundTransactionId).ToListAsync();

        originalLegs.Should().HaveCount(2, "o estorno não deve apagar ou alterar as linhas originais");
        refundLegs.Should().HaveCount(2);
        refundLegs.Should().OnlyContain(r => originalLegs.Any(o => o.AccountId == r.AccountId && o.Amount == r.Amount && o.Direction != r.Direction));

        var availableAfterRefund = await ledger.GetAvailableBalanceAsync(buyer);
        availableAfterRefund.Should().Be(500, "o estorno devolve o saldo ao estado anterior à captura");
    }

    [Fact]
    public async Task Hold_acima_do_saldo_disponivel_e_rejeitado()
    {
        await using var db = NewContext();
        var ledger = new LedgerService(db);
        var buyer = await SeedFundedAccountAsync(db, 100);

        var result = await ledger.HoldFundsAsync(buyer, Guid.NewGuid(), 200);

        result.Success.Should().BeFalse();
        result.Available.Should().Be(100);

        var holds = await db.Holds.Where(h => h.AccountId == buyer).ToListAsync();
        holds.Should().BeEmpty();
    }
}
