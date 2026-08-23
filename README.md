# Dracma

A fantasy auction house where every bid is a distributed transaction — orchestrated saga with
compensation, double-entry ledger, and audit trail with redaction.

> Portfolio project demonstrating: orchestrated saga, transactional outbox, idempotency,
> double-entry accounting, and privacy-by-design audit trail.

## How to run

```bash
# Prerequisite: Docker Desktop running
dotnet run --project src/Dracma.AppHost
```

The Aspire dashboard opens at `https://localhost:17090`.

## Architecture

```
React 19 → Gateway (YARP + JWT + SignalR)
                ↓ YARP           ↓ SignalR
         Wallet  Market  Orchestrator  Audit
              ↘     ↙        ↓
                RabbitMQ (MassTransit 8)
```

Five services, four logical databases on the same SQL Server instance, zero cross-service JOINs.

## Decisions and trade-offs

See [`docs/decisions.md`](docs/decisions.md).

## What's not here (and why)

| Missing | What I'd do |
|---|---|
| Refresh token | Rotating, with reuse detection, HttpOnly cookie |
| Rate limiting | `AddRateLimiter` per player |
| Durable scheduler | RabbitMQ delayed exchange or Quartz |
| Audit retention | Date-based partitioning + purge policy |

## Tests

```bash
dotnet test
```
