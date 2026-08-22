using Dracma.Contracts.Commands;
using Dracma.Contracts.Events;
using Dracma.Wallet.Services;
using MassTransit;

namespace Dracma.Wallet.Consumers;

public class CaptureFundsConsumer(LedgerService ledger) : IConsumer<CaptureFunds>
{
    public async Task Consume(ConsumeContext<CaptureFunds> context)
    {
        var cmd = context.Message;
        var result = await ledger.CaptureFundsAsync(cmd.HoldId, context.CancellationToken);

        if (result.Success)
        {
            await context.Publish(new FundsCaptured(cmd.CorrelationId, cmd.BidId, result.TransactionId));
        }
        else
        {
            await context.Publish(new FundsCaptureFailed(cmd.CorrelationId, cmd.BidId, result.FailureReason!));
        }
    }
}
