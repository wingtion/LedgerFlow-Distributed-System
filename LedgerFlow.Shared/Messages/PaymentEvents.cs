namespace LedgerFlow.Shared.Messages;

// Event 1: The User clicked "Pay"
public record PaymentSubmitted
{
    public Guid TransactionId { get; init; }
    public Guid UserId { get; init; }
    public decimal Amount { get; init; }
}

// Event 2: The Orchestrator tells the Wallet to deduct money
public record DeductFunds
{
    public Guid TransactionId { get; init; }
    public Guid UserId { get; init; }
    public decimal Amount { get; init; }
}

// Event 3: Wallet says "Done"
public record FundsDeducted
{
    public Guid TransactionId { get; init; }
}

// Event 4: Wallet says "Not enough money"
public record FundsDeductionFailed
{
    public Guid TransactionId { get; init; }
    public string Reason { get; init; }
}

// 5. Orchestrator commands Bank to receive money
public record DepositToBank
{
    public Guid TransactionId { get; init; }
    public decimal Amount { get; init; }
}

// 6. Bank says "I got it"
public record BankDepositCompleted
{
    public Guid TransactionId { get; init; }
}

// 7. Bank says "I failed"
public record BankDepositFailed
{
    public Guid TransactionId { get; init; }
    public string Reason { get; init; }
}

// 8. Orchestrator commands Wallet to REFUND (Compensating Action)
public record RefundFunds
{
    public Guid TransactionId { get; init; }
    public Guid UserId { get; init; } 
    public decimal Amount { get; init; }
}