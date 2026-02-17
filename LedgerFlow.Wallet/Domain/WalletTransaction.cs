namespace LedgerFlow.Wallet.Domain;

public class WalletTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public string Description { get; set; } 

    public Guid CorrelationId { get; set; }
}