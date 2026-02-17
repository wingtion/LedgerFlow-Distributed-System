using LedgerFlow.Shared.Messages;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

namespace LedgerFlow.PaymentAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;

    public PaymentController(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    [HttpPost]
    public async Task<IActionResult> SubmitPayment([FromBody] PaymentRequest request)
    {
        var transactionId = Guid.NewGuid();

        // This pushes the message to RabbitMQ
        await _publishEndpoint.Publish(new PaymentSubmitted
        {
            TransactionId = transactionId,
            UserId = request.UserId,
            Amount = request.Amount
        });

        return Accepted(new { TransactionId = transactionId, Status = "Processing" });
    }
}

public record PaymentRequest(Guid UserId, decimal Amount);