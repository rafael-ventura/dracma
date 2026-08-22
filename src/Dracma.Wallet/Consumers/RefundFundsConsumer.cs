using Dracma.Contracts.Commands;
using Dracma.Contracts.Events;
using Dracma.Wallet.Services;
using MassTransit;

namespace Dracma.Wallet.Consumers;

public class RefundFundsConsumer(LedgerService ledger) : IConsumer<RefundFunds>
{
    public async Task Consume(ConsumeContext<RefundFunds> context)
    {
        var cmd = context.Message;
        var refundTransactionId = await ledger.RefundFundsAsync(cmd.TransactionId, cmd.Reason, context.CancellationToken);
        await context.Publish(new FundsRefunded(cmd.CorrelationId, cmd.BidId, refundTransactionId));
    }
}
