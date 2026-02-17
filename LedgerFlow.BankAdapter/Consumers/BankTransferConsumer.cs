using LedgerFlow.Shared.Messages;
using MassTransit;

namespace LedgerFlow.BankAdapter.Consumers;

public class BankTransferConsumer : IConsumer<DepositToBank>
{
    private readonly ILogger<BankTransferConsumer> _logger;

    public BankTransferConsumer(ILogger<BankTransferConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DepositToBank> context)
    {
        _logger.LogInformation($"[Bank] Attempting to deposit {context.Message.Amount}...");

        // SIMULATE FAILURE: 50% chance to fail
        if (Random.Shared.Next(0, 10) < 5)
        {
            _logger.LogError("[Bank] Connection Failed! triggers Rollback.");

            await context.Publish(new BankDepositFailed
            {
                TransactionId = context.Message.TransactionId,
                Reason = "Simulated Network Crash"
            });
            return;
        }

        // SIMULATE SUCCESS
        await Task.Delay(500); // Fake processing time
        _logger.LogInformation("[Bank] Deposit Successful.");

        await context.Publish(new BankDepositCompleted
        {
            TransactionId = context.Message.TransactionId
        });
    }
}