using Dracma.Contracts.Commands;
using Dracma.Contracts.Events;
using Dracma.Wallet.Services;
using MassTransit;

namespace Dracma.Wallet.Consumers;

public class HoldFundsConsumer(LedgerService ledger) : IConsumer<HoldFunds>
{
    public async Task Consume(ConsumeContext<HoldFunds> context)
    {
        var cmd = context.Message;
        var result = await ledger.HoldFundsAsync(cmd.AccountId, cmd.BidId, cmd.Amount, context.CancellationToken);

        if (result.Success)
        {
            await context.Publish(new FundsHeld(cmd.CorrelationId, cmd.BidId, result.HoldId, cmd.Amount));
        }
        else
        {
            await context.Publish(new FundsRejected(cmd.CorrelationId, cmd.BidId, "insufficient funds", result.Available));
        }
    }
}
