using MassTransit;

namespace LedgerFlow.Orchestrator.StateMachines;

public class PaymentState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; } 
    public string CurrentState { get; set; } 

    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}