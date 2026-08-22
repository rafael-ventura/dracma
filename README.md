# Dracma

Uma casa de leilões de fantasia onde cada lance é uma transação distribuída — saga com compensação, ledger de partidas dobradas e auditoria com redação.

> Portfolio project demonstrating: orchestrated saga, transactional outbox, idempotency, double-entry accounting, and privacy-by-design audit trail.

## Como rodar

```bash
# Pré-requisito: Docker Desktop rodando
dotnet run --project src/Dracma.AppHost
```

O dashboard Aspire abre em `https://localhost:17090`.

## Arquitetura

```
React 19 → Gateway (YARP + JWT + SignalR)
                ↓ YARP           ↓ SignalR
         Wallet  Market  Orchestrator  Audit
              ↘     ↙        ↓
                RabbitMQ (MassTransit 8)
```

Cinco serviços, quatro bancos lógicos no mesmo SQL Server, zero JOINs cross-service.

## Decisões e trade-offs

Ver [`docs/decisions.md`](docs/decisions.md).

## O que não está aqui (e por quê)

| Ausente | O que eu faria |
|---|---|
| Refresh token | Rotativo com detecção de reuso, cookie HttpOnly |
| Rate limiting | `AddRateLimiter` por jogador |
| Scheduler durável | RabbitMQ delayed exchange ou Quartz |
| Retenção de auditoria | Particionamento por data + política de expurgo |

## Testes

```bash
dotnet test
```
