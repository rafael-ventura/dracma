# Dracma — Guia de Contexto para o Claude Code

Projeto de portfólio: casa de leilões com economia de lances (dracmas).
Demonstra saga orquestrada, Auth & Capture pattern, ledger double-entry, outbox transacional e auditoria com redação.
**Objetivo real:** sustentar 40 minutos de conversa técnica em entrevista.

---

## Stack

| Componente | Versão | Nota crítica |
|---|---|---|
| .NET | 10.0.400 | LTS |
| Aspire SDK | 13.5.0 | NuGet direto, workload obsoleto no .NET 10 |
| Aspire.Hosting.NodeJs | **9.5.2** | Versioning diferente do resto do Aspire |
| MassTransit | 8.x | ⚠️ v9 é paga (comercial). NUNCA subir pra v9 |
| EF Core | 10.x | |
| React | 19 + Vite + Tailwind v4 | Frontend em `dracma-web/` |

## Arquitetura — regra inviolável

Nenhum serviço acessa o banco de outro. Nem JOIN cross-database. Comunicação só por mensagem (RabbitMQ) ou HTTP entre serviços.

```
Gateway → YARP → Wallet | Market | Orchestrator | Audit
       ↕ SignalR (saga updates ao vivo pro browser)
Todos os serviços ↔ RabbitMQ (MassTransit 8)
```

## Serviços e responsabilidades

| Serviço | Banco | Dono de | Nunca faz |
|---|---|---|---|
| Gateway | authdb | Sessão, JWT, roteamento, SignalR | Regra de negócio |
| Wallet | walletdb | Ledger, holds, saldo | Saber o que é um item |
| Market | marketdb | Catálogo de leilões, reservas de itens | Saber quanto o jogador tem |
| Orchestrator | orchestratordb | Saga state machine | Guardar dinheiro ou estoque |
| Audit | auditdb | Trilha redigida de auditoria | Ser consultado por outros serviços |

## Estado atual do projeto

> ⚠️ **Comece por [`docs/PROXIMOS-PASSOS.md`](docs/PROXIMOS-PASSOS.md)**: estado real verificado em
> 2026-12-10 (Dias 1–3 feitos; próximo é o Dia 4), setup do ambiente e roadmap restante.
> A lista abaixo é o histórico original do Dia 1/2.

### ✅ Feito (Dia 1)
- Solution `Dracma.slnx` com 12 projetos
- AppHost configurado (SQL Server + RabbitMQ + 5 serviços + frontend)
- ServiceDefaults com OpenTelemetry
- Contracts completos (todos os Commands e Events da saga)
- Shared: `RedactAttribute` + `Redactor` (HMAC com pepper, não SHA256 puro)
- Gateway: `POST /auth/login` → JWT HS256, seed de 2 jogadores, middleware de CorrelationId, YARP configurado
- Build limpo, 0 erros, 0 warnings

### 🔲 Próximo: Dia 2 — Wallet (ledger)
1. Migrations: `Accounts`, `LedgerEntries`, `Holds` + tabelas MassTransit outbox
2. `HoldFundsConsumer` — lock pessimista com `UPDLOCK, HOLDLOCK`
3. `CaptureFundsConsumer` — lançamentos double-entry (TransactionId agrupa as pernas)
4. `ReleaseFundsConsumer` — libera hold SEM rastro no ledger
5. `RefundFundsConsumer` — lançamentos INVERSOS COM rastro (não apaga, compensa)
6. `GET /api/wallet/balance`
7. Testes de invariante (ver abaixo)

### Dias seguintes
- Dia 3: Market + frontend base (catálogo + saldo na tela)
- Dia 4: Orchestrator saga caminho feliz + SignalR visualizador
- Dia 5: Compensações + timeouts + sabotagem (X-Chaos header)
- Dia 6: Audit com redação na escrita
- Dia 7: Estética frontend (paleta parchment), README, ADRs

## Conceitos críticos — entender antes de implementar

### Hold vs Lançamento
- **Hold**: promessa de movimento. Não entra no ledger. Pode ser liberado sem rastro.
- **LedgerEntry**: movimento real. Uma vez criado, NUNCA é apagado. Estorno cria linhas novas no sentido inverso.
- Saldo disponível = Σ(créditos) − Σ(débitos) − Σ(holds ativos)

### Compensação vs Rollback
- Rollback finge que não aconteceu.
- Compensação registra que aconteceu E foi desfeito.
- `ReleaseFunds` = compensação de hold (sem rastro — nada havia sido lançado)
- `RefundFunds` = compensação de captura (COM rastro — dinheiro havia saído)

### Redação de auditoria
- A redação acontece NA ESCRITA, no serviço de origem — nunca na leitura
- `[Redact(RedactMode.Hash)]` usa HMAC com pepper (não SHA256 puro — espaço enumerável)
- O Audit recebe o payload já redigido via `AuditEntryRecorded`

### Sabotagem (chaos injection)
- Header `X-Chaos: fail-stock | fail-capture | fail-delivery | timeout-stock | timeout-funds`
- Só funciona fora de produção E com role `gamemaster`
- Demonstra compensação ao vivo no visualizador

## Contas de sistema (seed do Wallet)
- `MINT` — de onde dracmas entram no mundo
- `HOUSE_REVENUE` — para onde vai a comissão da casa de leilões

## Jogadores seed (Gateway)
- `rafa / senha123` — role: player, AccountId: `aaaa0000-...-0001`
- `leiloeiro / mestre123` — role: gamemaster, AccountId: `aaaa0000-...-0002`

## Testes obrigatórios do Wallet (Dia 2)
```
Toda_transacao_tem_debitos_iguais_a_creditos
Saldo_disponivel_desconta_holds_ativos
Estorno_cria_lancamentos_novos_e_nao_apaga_os_originais  ← prova a distinção compensação/rollback
Hold_acima_do_saldo_disponivel_e_rejeitado
```

## Agentes disponíveis
- `/dotnet-bug-hunter` — para exceptions, testes falhando, erros de compilação em C#
- `/dracma-frontend` — para qualquer coisa React/TypeScript/Tailwind

## Convenções de commit
Formato: `feat: texto curto` — uma linha, sem ponto final, bem direto.

## Lista de corte (se o tempo apertar)
Nesta ordem (menor impacto primeiro):
1. Página `/ledger` — ledger existe, só sem tela
2. Branch de timeout — mantém compensações, corta o scheduler
3. Role `gamemaster` — todos veem tudo
4. `Audit` como serviço próprio → dobrar no Gateway

**Nunca cortar:** visualizador de saga, compensação com rastro no ledger, redação na escrita.
