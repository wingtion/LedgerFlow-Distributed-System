using LedgerFlow.Shared.Messages;
using LedgerFlow.Wallet.Domain;
using LedgerFlow.Wallet.Infrastructure;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace LedgerFlow.Wallet.Consumers;

public class DeductFundsConsumer : IConsumer<DeductFunds>
{
    private readonly WalletDbContext _dbContext;
    private readonly ILogger<DeductFundsConsumer> _logger;

    public DeductFundsConsumer(WalletDbContext dbContext, ILogger<DeductFundsConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DeductFunds> context)
    {
        var message = context.Message;
        _logger.LogInformation($"[Wallet] Processing deduction for {message.Amount:C} (User: {message.UserId})");

        // 1. Calculate Current Balance (Sum of all transactions)
        var currentBalance = await _dbContext.Transactions
            .Where(t => t.AccountId == message.UserId)
            .SumAsync(t => t.Amount);

        // 2. Validation Rule: No Overdraft
        if (currentBalance < message.Amount)
        {
            _logger.LogWarning($"[Wallet] Insufficient funds. Balance: {currentBalance}, Request: {message.Amount}");

            await context.Publish(new FundsDeductionFailed
            {
                TransactionId = message.TransactionId,
                Reason = "Insufficient Funds"
            });
            return;
        }

        // 3. Deduct Money (Create a negative transaction)
        var transaction = new WalletTransaction
        {
            AccountId = message.UserId,
            Amount = -message.Amount, // Negative!
            Description = "Purchase Deduction",
            CorrelationId = message.TransactionId
        };

        _dbContext.Transactions.Add(transaction);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("[Wallet] Deduction successful.");

        // 4. Reply with Success
        await context.Publish(new FundsDeducted
        {
            TransactionId = message.TransactionId
        });
    }
}