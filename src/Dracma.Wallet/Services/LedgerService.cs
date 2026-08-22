using Dracma.Shared;
using Dracma.Wallet.Data;
using Dracma.Wallet.Domain;
using Microsoft.EntityFrameworkCore;

namespace Dracma.Wallet.Services;

// Toda a lógica de negócio do ledger mora aqui, separada dos consumers do MassTransit,
// para que os testes de invariante rodem contra EF InMemory sem precisar de RabbitMQ.
public class LedgerService(WalletDbContext db)
{
    public async Task<int> GetAvailableBalanceAsync(Guid accountId, CancellationToken ct = default)
    {
        var credits = await db.LedgerEntries
            .Where(l => l.AccountId == accountId && l.Direction == LedgerDirection.Credit)
            .SumAsync(l => (int?)l.Amount, ct) ?? 0;

        var debits = await db.LedgerEntries
            .Where(l => l.AccountId == accountId && l.Direction == LedgerDirection.Debit)
            .SumAsync(l => (int?)l.Amount, ct) ?? 0;

        var activeHolds = await db.Holds
            .Where(h => h.AccountId == accountId && h.Status == HoldStatus.Active)
            .SumAsync(h => (int?)h.Amount, ct) ?? 0;

        return credits - debits - activeHolds;
    }

    // Lock pessimista: em SQL Server, trava a linha da Account antes de somar créditos/débitos/holds,
    // pra que dois HoldFunds concorrentes na mesma conta não passem ambos no cheque de saldo
    // disponível (race entre o SELECT e o INSERT do hold). EF InMemory (usado nos testes de
    // invariante) não é um provider relacional — BeginTransaction lançaria — então a transação
    // e o hint de lock só rodam contra SQL Server de verdade.
    public async Task<HoldResult> HoldFundsAsync(Guid accountId, Guid bidId, int amount, CancellationToken ct = default)
    {
        var isSqlServer = db.Database.IsSqlServer();
        var tx = isSqlServer ? await db.Database.BeginTransactionAsync(ct) : null;
        try
        {
            if (isSqlServer)
            {
                await db.Database.ExecuteSqlRawAsync(
                    "SELECT Id FROM Accounts WITH (UPDLOCK, HOLDLOCK) WHERE Id = {0}",
                    [accountId], ct);
            }

            var available = await GetAvailableBalanceAsync(accountId, ct);
            if (available < amount)
            {
                if (tx is not null) await tx.RollbackAsync(ct);
                return HoldResult.Rejected(available);
            }

            var hold = new Hold
            {
                Id           = Guid.NewGuid(),
                BidId        = bidId,
                AccountId    = accountId,
                Amount       = amount,
                Status       = HoldStatus.Active,
                CreatedAtUtc = DateTime.UtcNow,
            };
            db.Holds.Add(hold);
            await db.SaveChangesAsync(ct);
            if (tx is not null) await tx.CommitAsync(ct);

            return HoldResult.Ok(hold.Id);
        }
        finally
        {
            if (tx is not null) await tx.DisposeAsync();
        }
    }

    // Lançamentos double-entry: débito no comprador, crédito na casa — mesma TransactionId
    // agrupa as duas pernas. O hold em si nunca aparece no ledger, só é marcado Captured.
    public async Task<CaptureResult> CaptureFundsAsync(Guid holdId, CancellationToken ct = default)
    {
        var hold = await db.Holds.FirstOrDefaultAsync(h => h.Id == holdId, ct);
        if (hold is null || hold.Status != HoldStatus.Active)
            return CaptureResult.Failed("hold not found or not active");

        var transactionId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        db.LedgerEntries.AddRange(
            new LedgerEntry
            {
                Id = Guid.NewGuid(), TransactionId = transactionId, AccountId = hold.AccountId,
                Amount = hold.Amount, Direction = LedgerDirection.Debit, BidId = hold.BidId,
                Reason = "Captura de lance vencedor", CreatedAtUtc = now,
            },
            new LedgerEntry
            {
                Id = Guid.NewGuid(), TransactionId = transactionId, AccountId = WellKnownAccounts.HouseRevenue,
                Amount = hold.Amount, Direction = LedgerDirection.Credit, BidId = hold.BidId,
                Reason = "Captura de lance vencedor", CreatedAtUtc = now,
            });

        hold.Status = HoldStatus.Captured;
        hold.ResolvedAtUtc = now;

        await db.SaveChangesAsync(ct);
        return CaptureResult.Ok(transactionId);
    }

    // Compensação SEM rastro: nada havia sido lançado no ledger, então só libera o hold.
    public async Task ReleaseFundsAsync(Guid holdId, string reason, CancellationToken ct = default)
    {
        var hold = await db.Holds.FirstOrDefaultAsync(h => h.Id == holdId, ct);
        if (hold is null || hold.Status != HoldStatus.Active) return;

        hold.Status = HoldStatus.Released;
        hold.ReleaseReason = reason;
        hold.ResolvedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
    }

    // Compensação COM rastro: dinheiro havia saído, então o estorno cria lançamentos NOVOS
    // no sentido inverso (nova TransactionId) em vez de apagar ou alterar os originais.
    public async Task<Guid> RefundFundsAsync(Guid originalTransactionId, string reason, CancellationToken ct = default)
    {
        var originalLegs = await db.LedgerEntries
            .Where(l => l.TransactionId == originalTransactionId)
            .ToListAsync(ct);

        var refundTransactionId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        foreach (var leg in originalLegs)
        {
            db.LedgerEntries.Add(new LedgerEntry
            {
                Id            = Guid.NewGuid(),
                TransactionId = refundTransactionId,
                AccountId     = leg.AccountId,
                Amount        = leg.Amount,
                Direction     = leg.Direction == LedgerDirection.Debit ? LedgerDirection.Credit : LedgerDirection.Debit,
                BidId         = leg.BidId,
                Reason        = $"Estorno: {reason}",
                CreatedAtUtc  = now,
            });
        }

        await db.SaveChangesAsync(ct);
        return refundTransactionId;
    }
}
