using Dracma.Contracts.Commands;
using Dracma.Contracts.Events;
using Dracma.Market.Services;
using MassTransit;

namespace Dracma.Market.Consumers;

public class ReserveAuctionConsumer(AuctionService auctions) : IConsumer<ReserveAuction>
{
    public async Task Consume(ConsumeContext<ReserveAuction> context)
    {
        var cmd = context.Message;
        var result = await auctions.ReserveAuctionAsync(cmd.AuctionId, cmd.BidId, cmd.Quantity, context.CancellationToken);

        if (result.Success)
        {
            await context.Publish(new AuctionReserved(cmd.CorrelationId, cmd.BidId, result.ReservationId));
        }
        else
        {
            await context.Publish(new AuctionUnavailable(cmd.CorrelationId, cmd.BidId, "insufficient stock", result.Remaining));
        }
    }
}
