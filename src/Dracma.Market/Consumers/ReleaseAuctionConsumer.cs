using Dracma.Contracts.Commands;
using Dracma.Contracts.Events;
using Dracma.Market.Services;
using MassTransit;

namespace Dracma.Market.Consumers;

public class ReleaseAuctionConsumer(AuctionService auctions) : IConsumer<ReleaseAuction>
{
    public async Task Consume(ConsumeContext<ReleaseAuction> context)
    {
        var cmd = context.Message;
        await auctions.ReleaseAuctionAsync(cmd.ReservationId, cmd.Reason, context.CancellationToken);
        await context.Publish(new AuctionReleased(cmd.CorrelationId, cmd.BidId, cmd.ReservationId));
    }
}
