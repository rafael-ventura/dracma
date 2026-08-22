using Dracma.Market.Data;
using Dracma.Market.Domain;
using Dracma.Market.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dracma.Market.Tests;

public class AuctionServiceTests
{
    private static MarketDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<MarketDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new MarketDbContext(options);
    }

    private static async Task<Guid> SeedAuctionAsync(MarketDbContext db, int stock)
    {
        var auctionId = Guid.NewGuid();
        db.Auctions.Add(new Auction { Id = auctionId, ItemName = "Item de teste", Stock = stock });
        await db.SaveChangesAsync();
        return auctionId;
    }

    [Fact]
    public async Task Confirmar_transferencia_decrementa_o_estoque()
    {
        await using var db = NewContext();
        var auctions = new AuctionService(db);
        var auctionId = await SeedAuctionAsync(db, 5);

        var reservation = await auctions.ReserveAuctionAsync(auctionId, Guid.NewGuid(), 2);
        await auctions.ConfirmTransferAsync(reservation.ReservationId);

        var auction = await db.Auctions.FirstAsync(a => a.Id == auctionId);
        auction.Stock.Should().Be(3);
    }

    [Fact]
    public async Task Estoque_disponivel_desconta_reservas_ativas()
    {
        await using var db = NewContext();
        var auctions = new AuctionService(db);
        var auctionId = await SeedAuctionAsync(db, 5);

        await auctions.ReserveAuctionAsync(auctionId, Guid.NewGuid(), 3);

        var available = await auctions.GetAvailableStockAsync(auctionId);
        available.Should().Be(2);
    }

    [Fact]
    public async Task Liberar_reserva_nao_altera_o_estoque()
    {
        await using var db = NewContext();
        var auctions = new AuctionService(db);
        var auctionId = await SeedAuctionAsync(db, 5);

        var reservation = await auctions.ReserveAuctionAsync(auctionId, Guid.NewGuid(), 3);
        await auctions.ReleaseAuctionAsync(reservation.ReservationId, "lance cancelado");

        var auction = await db.Auctions.FirstAsync(a => a.Id == auctionId);
        auction.Stock.Should().Be(5, "a reserva nunca havia decrementado o estoque de verdade");

        var available = await auctions.GetAvailableStockAsync(auctionId);
        available.Should().Be(5, "liberar a reserva devolve o estoque disponível ao estado anterior");
    }

    [Fact]
    public async Task Reserva_acima_do_estoque_disponivel_e_rejeitada()
    {
        await using var db = NewContext();
        var auctions = new AuctionService(db);
        var auctionId = await SeedAuctionAsync(db, 1);

        var result = await auctions.ReserveAuctionAsync(auctionId, Guid.NewGuid(), 2);

        result.Success.Should().BeFalse();
        result.Remaining.Should().Be(1);

        var reservations = await db.Reservations.Where(r => r.AuctionId == auctionId).ToListAsync();
        reservations.Should().BeEmpty();
    }
}
