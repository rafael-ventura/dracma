using Dracma.Market.Data;
using Dracma.Market.Domain;
using Microsoft.EntityFrameworkCore;

namespace Dracma.Market.Services;

// Lógica de negócio do catálogo/reservas, separada dos consumers do MassTransit,
// para que os testes de invariante rodem contra EF InMemory sem precisar de RabbitMQ.
public class AuctionService(MarketDbContext db)
{
    public async Task<int> GetAvailableStockAsync(Guid auctionId, CancellationToken ct = default)
    {
        var auction = await db.Auctions.FirstOrDefaultAsync(a => a.Id == auctionId, ct);
        if (auction is null) return 0;

        var activeReserved = await db.Reservations
            .Where(r => r.AuctionId == auctionId && r.Status == ReservationStatus.Active)
            .SumAsync(r => (int?)r.Quantity, ct) ?? 0;

        return auction.Stock - activeReserved;
    }

    // Lock pessimista: em SQL Server, trava a linha do Auction antes de somar reservas ativas,
    // pra que duas ReserveAuction concorrentes no mesmo item não passem ambas no cheque de
    // estoque disponível (race entre o SELECT e o INSERT da reserva). EF InMemory (usado nos
    // testes de invariante) não é um provider relacional — BeginTransaction lançaria — então
    // a transação e o hint de lock só rodam contra SQL Server de verdade.
    public async Task<ReserveResult> ReserveAuctionAsync(Guid auctionId, Guid bidId, int quantity, CancellationToken ct = default)
    {
        var isSqlServer = db.Database.IsSqlServer();
        var tx = isSqlServer ? await db.Database.BeginTransactionAsync(ct) : null;
        try
        {
            if (isSqlServer)
            {
                await db.Database.ExecuteSqlRawAsync(
                    "SELECT Id FROM Auctions WITH (UPDLOCK, HOLDLOCK) WHERE Id = {0}",
                    [auctionId], ct);
            }

            var available = await GetAvailableStockAsync(auctionId, ct);
            if (available < quantity)
            {
                if (tx is not null) await tx.RollbackAsync(ct);
                return ReserveResult.Rejected(available);
            }

            var reservation = new Reservation
            {
                Id           = Guid.NewGuid(),
                BidId        = bidId,
                AuctionId    = auctionId,
                Quantity     = quantity,
                Status       = ReservationStatus.Active,
                CreatedAtUtc = DateTime.UtcNow,
            };
            db.Reservations.Add(reservation);
            await db.SaveChangesAsync(ct);
            if (tx is not null) await tx.CommitAsync(ct);

            return ReserveResult.Ok(reservation.Id);
        }
        finally
        {
            if (tx is not null) await tx.DisposeAsync();
        }
    }

    // Transferência confirmada: consome o estoque de verdade. A reserva em si nunca
    // altera o estoque, só é marcada Confirmed depois que o Stock é decrementado.
    public async Task<TransferResult> ConfirmTransferAsync(Guid reservationId, CancellationToken ct = default)
    {
        var reservation = await db.Reservations.FirstOrDefaultAsync(r => r.Id == reservationId, ct);
        if (reservation is null || reservation.Status != ReservationStatus.Active)
            return TransferResult.Failed("reservation not found or not active");

        var auction = await db.Auctions.FirstOrDefaultAsync(a => a.Id == reservation.AuctionId, ct);
        if (auction is null)
            return TransferResult.Failed("auction not found");

        auction.Stock -= reservation.Quantity;

        reservation.Status = ReservationStatus.Confirmed;
        reservation.ResolvedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return TransferResult.Ok();
    }

    // Compensação SEM rastro: o estoque nunca foi decrementado, então só libera a reserva.
    public async Task ReleaseAuctionAsync(Guid reservationId, string reason, CancellationToken ct = default)
    {
        var reservation = await db.Reservations.FirstOrDefaultAsync(r => r.Id == reservationId, ct);
        if (reservation is null || reservation.Status != ReservationStatus.Active) return;

        reservation.Status = ReservationStatus.Released;
        reservation.ReleaseReason = reason;
        reservation.ResolvedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
    }
}
