using LedgerFlow.Shared.Messages;
using LedgerFlow.Wallet.Domain;
using LedgerFlow.Wallet.Infrastructure;
using MassTransit;

namespace LedgerFlow.Wallet.Consumers;

public class RefundFundsConsumer : IConsumer<RefundFunds>
{
    private readonly WalletDbContext _dbContext;
    private readonly ILogger<RefundFundsConsumer> _logger;

    public RefundFundsConsumer(WalletDbContext dbContext, ILogger<RefundFundsConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<RefundFunds> context)
    {
        _logger.LogWarning($"[Wallet] PROCESSING REFUND for Transaction {context.Message.TransactionId}");

        var refundTx = new WalletTransaction
        {
            Id = Guid.NewGuid(),
            AccountId = context.Message.UserId,
            Amount = context.Message.Amount, 
            Description = "REFUND - Compensation",
            Timestamp = DateTime.UtcNow,
            CorrelationId = context.Message.TransactionId
        };

        _dbContext.Transactions.Add(refundTx);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation($"[Wallet] Refund of {context.Message.Amount:C} applied successfully.");
    }
}