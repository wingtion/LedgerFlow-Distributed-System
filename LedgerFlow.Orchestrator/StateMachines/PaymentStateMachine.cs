using LedgerFlow.Shared.Messages;
using MassTransit;

namespace LedgerFlow.Orchestrator.StateMachines;

public class PaymentStateMachine : MassTransitStateMachine<PaymentState>
{
    public State Processing { get; private set; }
    public State TransferringToBank { get; private set; }

    public Event<PaymentSubmitted> PaymentSubmitted { get; private set; }
    public Event<FundsDeducted> FundsDeducted { get; private set; }
    public Event<FundsDeductionFailed> FundsDeductionFailed { get; private set; }
    public Event<BankDepositCompleted> BankDepositCompleted { get; private set; }
    public Event<BankDepositFailed> BankDepositFailed { get; private set; }

    public PaymentStateMachine()
    {
        InstanceState(x => x.CurrentState);

        Event(() => PaymentSubmitted, x => x.CorrelateById(m => m.Message.TransactionId));
        Event(() => FundsDeducted, x => x.CorrelateById(m => m.Message.TransactionId));
        Event(() => FundsDeductionFailed, x => x.CorrelateById(m => m.Message.TransactionId));
        Event(() => BankDepositCompleted, x => x.CorrelateById(m => m.Message.TransactionId));
        Event(() => BankDepositFailed, x => x.CorrelateById(m => m.Message.TransactionId));

        Initially(
            When(PaymentSubmitted)
                .Then(context =>
                {
                    context.Saga.UserId = context.Message.UserId;
                    context.Saga.Amount = context.Message.Amount;
                    context.Saga.CreatedAt = DateTime.UtcNow;

                    Console.WriteLine($"[Orchestrator] Transaction {context.Message.TransactionId} Started. Amount: {context.Message.Amount}");
                })
                .TransitionTo(Processing)
                .Publish(context => new DeductFunds
                {
                    TransactionId = context.Message.TransactionId,
                    UserId = context.Message.UserId,
                    Amount = context.Message.Amount
                })
        );

        During(Processing,
            When(FundsDeducted)
                .Then(context => Console.WriteLine($"[Orchestrator] Wallet Deducted. Sending to Bank..."))
                .TransitionTo(TransferringToBank)
                .Publish(context => new DepositToBank
                {
                    TransactionId = context.Message.TransactionId,
                    Amount = context.Saga.Amount
                }),

            When(FundsDeductionFailed)
                .Then(context => Console.WriteLine($"[Orchestrator] Wallet Check Failed: {context.Message.Reason}"))
                .Finalize()
        );

        During(TransferringToBank,
            When(BankDepositCompleted)
                .Then(context => Console.WriteLine($"[Orchestrator] Success! Transaction Complete."))
                .Finalize(),

            When(BankDepositFailed)
                .Then(context => Console.WriteLine($"[Orchestrator] Bank Failed! Compensating (Refunding) User {context.Saga.UserId}..."))
                .Publish(context => new RefundFunds
                {
                    TransactionId = context.Message.TransactionId,
                    UserId = context.Saga.UserId, 
                    Amount = context.Saga.Amount
                })
                .Finalize()
        );
    }
}