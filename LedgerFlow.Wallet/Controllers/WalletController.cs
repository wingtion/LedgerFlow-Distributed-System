using LedgerFlow.Wallet.Domain;
using LedgerFlow.Wallet.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LedgerFlow.Wallet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WalletController : ControllerBase
{
    private readonly WalletDbContext _dbContext;

    public WalletController(WalletDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request)
    {
        var transaction = new WalletTransaction
        {
            Id = Guid.NewGuid(),
            AccountId = request.UserId,
            Amount = request.Amount, // Positive Amount
            Description = "Initial Deposit",
            Timestamp = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        };

        _dbContext.Transactions.Add(transaction);
        await _dbContext.SaveChangesAsync();

        return Ok(new { Message = "Funds Deposited", Balance = request.Amount });
    }

    [HttpGet("{userId}/balance")]
    public async Task<IActionResult> GetBalance(Guid userId)
    {
        var balance = await _dbContext.Transactions
            .Where(t => t.AccountId == userId)
            .SumAsync(t => t.Amount);

        return Ok(new
        {
            UserId = userId,
            Balance = balance,
            Currency = "USD"
        });
    }

    [HttpGet("{userId}/history")]
    public async Task<IActionResult> GetHistory(Guid userId)
    {
        var transactions = await _dbContext.Transactions
            .Where(t => t.AccountId == userId)
            .OrderByDescending(t => t.Timestamp)
            .ToListAsync();

        return Ok(transactions);
    }
}

public record DepositRequest(Guid UserId, decimal Amount);