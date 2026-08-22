using Dracma.Contracts.Commands;
using Dracma.Contracts.Events;
using Dracma.Market.Services;
using MassTransit;

namespace Dracma.Market.Consumers;

public class ConfirmTransferConsumer(AuctionService auctions) : IConsumer<ConfirmTransfer>
{
    public async Task Consume(ConsumeContext<ConfirmTransfer> context)
    {
        var cmd = context.Message;
        var result = await auctions.ConfirmTransferAsync(cmd.ReservationId, context.CancellationToken);

        if (result.Success)
        {
            await context.Publish(new ItemTransferred(cmd.CorrelationId, cmd.BidId, cmd.ReservationId));
        }
        else
        {
            await context.Publish(new TransferFailed(cmd.CorrelationId, cmd.BidId, result.FailureReason!));
        }
    }
}
