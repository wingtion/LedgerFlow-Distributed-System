# LedgerFlow - Distributed Payment Orchestrator 💸

A high-concurrency, event-driven financial transaction system built with **.NET 8**. 
It implements the **Saga Orchestration Pattern** to manage distributed transactions across multiple microservices, ensuring data consistency even during partial system failures.

![Build Status](https://img.shields.io/badge/Build-Passing-brightgreen) ![Tech](https://img.shields.io/badge/Stack-.NET%208%20%7C%20RabbitMQ%20%7C%20Postgres-blue)

## Architecture

The system consists of 4 decoupled microservices using **MassTransit** for asynchronous communication.

*   **Payment API:** Accepts payment requests and triggers the Saga.
*   **Orchestrator:** A State Machine (Saga) that coordinates the workflow (Wallet -> Bank).
*   **Wallet Service:** Manages user balances using **Double-Entry Ledger** principles.
*   **Bank Adapter:** Simulates an external banking API (with Chaos Engineering to test resilience).

### System Flow
`[Payment API] -> (Event) -> [Orchestrator] <-> (Commands) <-> [Wallet] / [Bank]`

---

## Key Patterns & Features

### 1. Saga Orchestration (State Machine)
Instead of brittle HTTP chaining, an Orchestrator manages the transaction state.
*   **Happy Path:** Wallet Deduct -> Bank Deposit -> Complete.
*   **Unhappy Path:** If the Bank fails, the Orchestrator automatically issues a **Compensating Transaction** (Refund) to the Wallet.

### 2. The Transactional Outbox Pattern
Solved the "Dual-Write Problem" to guarantee atomicity.
*   Database updates (Postgres) and Event Publishing (RabbitMQ) happen in the same transaction.
*   Uses `MassTransit.EntityFrameworkCore` Outbox to ensure no messages are lost if the service crashes after a DB commit.

### 3. Distributed Tracing (OpenTelemetry + Jaeger)
Full observability into the request lifecycle.
*   Tracing configured across all microservices using **OpenTelemetry**.
*   **Jaeger** visualization for debugging latency and identifying failure points in the distributed flow.

---

## Tech Stack

*   **Framework:** .NET 8 (ASP.NET Core Web API)
*   **Messaging:** RabbitMQ (MassTransit)
*   **Database:** PostgreSQL (Entity Framework Core)
*   **Observability:** OpenTelemetry, Jaeger
*   **Containerization:** Docker & Docker Compose

---

## How to Run

**Prerequisites:** Docker Desktop installed.

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/YOUR_USERNAME/LedgerFlow-Distributed-System.git
    ```

2.  **Start Infrastructure:**
    ```bash
    docker-compose up -d
    ```
    *This spins up Postgres, RabbitMQ, and Jaeger.*

3.  **Run the Microservices:**
    Open the solution in Visual Studio and start all 4 projects (`PaymentAPI`, `Orchestrator`, `Wallet`, `BankAdapter`).

4.  **Test with Swagger:**
    *   Go to `localhost:5001/swagger` (PaymentAPI).
    *   POST `/api/payment` with Amount: `100`.

5.  **View Traces:**
    *   Open Jaeger at `http://localhost:16686`.
    *   Search for traces to see the distributed workflow.

---

## Resilience Testing (Chaos Engineering)

The **BankAdapter** service is configured to fail randomly (50% chance) to demonstrate the **Self-Healing** capabilities of the Saga.

*   **Log Output during Failure:**
    ```text
    [Bank] Connection Failed! triggers Rollback.
    [Orchestrator] Bank Failed! Compensating (Refunding) User...
    [Wallet] REFUND RECEIVED. Rolling back transaction.
    ```
