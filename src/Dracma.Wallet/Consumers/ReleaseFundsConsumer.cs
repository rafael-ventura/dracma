using Dracma.Contracts.Commands;
using Dracma.Contracts.Events;
using Dracma.Wallet.Services;
using MassTransit;

namespace Dracma.Wallet.Consumers;

public class ReleaseFundsConsumer(LedgerService ledger) : IConsumer<ReleaseFunds>
{
    public async Task Consume(ConsumeContext<ReleaseFunds> context)
    {
        var cmd = context.Message;
        await ledger.ReleaseFundsAsync(cmd.HoldId, cmd.Reason, context.CancellationToken);
        await context.Publish(new FundsReleased(cmd.CorrelationId, cmd.BidId, cmd.HoldId));
    }
}
