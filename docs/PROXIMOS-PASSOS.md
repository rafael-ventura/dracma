# Dracma — Próximos passos

> Documento de handoff pra próxima sessão de IA. Levantado em 2026-12-10, após clonar o repo
> numa máquina nova. **Nada foi implementado nesta sessão**: só diagnóstico e organização.
> Leia junto com o `CLAUDE.md` da raiz (contexto, regras e conceitos). A seção "Estado atual" do
> `CLAUDE.md` estava desatualizada: vale o que está aqui.

## 0. Objetivo do Rafael nesta fase

Além de terminar o roadmap, ele quer **aprender a debugar**:

- rodar o sistema inteiro localmente e acompanhar o fluxo passo a passo no debugger (breakpoints
  nos consumers, na saga, no gateway) e no dashboard do Aspire (traces e logs);
- mais tarde, **bugs plantados de propósito** pra ele caçar sozinho (ver seção 5).

Então: ao implementar, prefira passos pequenos e explique onde colocar breakpoints pra ver cada
etapa acontecendo. Compare com Angular/Vue quando explicar frontend (ele está aprendendo React).

## 1. Estado real (verificado em 2026-12-10)

| Parte | Estado |
|---|---|
| Build (`dotnet build Dracma.slnx`) | ✅ 0 erros (NuGet global corrigido, ver 2.1) |
| Testes | ✅ 8/8 passam (4 Wallet, 4 Market). `Orchestrator.Tests` e `Shared.Tests` estão **vazios** |
| Gateway | ✅ login JWT, seed de jogadores, YARP, CorrelationId. ⚠️ `AddSignalR()` registrado mas **nenhum hub mapeado** |
| Wallet (Dia 2) | ✅ ledger, holds, 4 consumers, `GET /api/wallet/balance/{accountId}`, testes de invariante |
| Market (Dia 3) | ✅ catálogo, reservas, 3 consumers, `GET /api/market/auctions[/{id}]` |
| Frontend (Dia 3) | ✅ login, saldo, lista e detalhe de leilões. Sem tela de lance |
| Orchestrator (Dia 4) | 🔲 só `Program.cs` vazio |
| Endpoint de dar lance | 🔲 não existe em lugar nenhum (quem publica `BidPlaced`?) |
| Chaos (`X-Chaos`) (Dia 5) | 🔲 campo `ChaosDirective` existe nos contratos, nenhum consumer usa |
| Audit (Dia 6) | 🔲 só `Program.cs` vazio. `Redactor` existe em Shared, sem testes |
| `docs/decisions.md` | 🔲 o README aponta pra ele, mas não existe |

Último commit de código: 2026-08-25 (`feat: catalogo de leiloes`).

## 2. Ambiente desta máquina (resolver antes de rodar)

Máquina: Acer Aspire, **8 GB de RAM**, SSD de 120 GB (~37 GB livres), Windows 11 Home.
.NET SDK 10.0.404 ✅, Node 22 ✅, `gh` ✅.

### 2.1 NuGet ✅ resolvido em 2026-12-10

O `%APPDATA%\NuGet\NuGet.Config` global tinha fontes mortas, e o restore falhava com `NU1301`.
Com autorização do Rafael:

- removidas `C:\Dev\packages` e `C:\Program Files (x86)\Microsoft SDKs\NuGetPackages\` (as pastas
  não existem nesta máquina);
- **desativado** (não apagado) o feed privado `jj` (Azure DevOps, de outro trabalho; dava 401).
  Para reativar: `dotnet nuget enable source jj`;
- backup do original: `%APPDATA%\NuGet\NuGet.Config.bak-2026-12-10`.

Agora `dotnet restore`/`build`/`test` funcionam direto. Opcional: um `nuget.config` na raiz do
repo com `<clear />` + nuget.org deixaria o projeto imune a isso em outras máquinas.

### 2.2 Sem Docker (bloqueia o `dotnet run` do AppHost)

O AppHost sobe SQL Server e RabbitMQ em contêineres. Nesta máquina não há Docker nem distro WSL.

**Recomendação:** instalar Docker Desktop com backend WSL2 (precisa de admin e reinício, então é
o Rafael quem faz). Com 8 GB de RAM:

- limitar o WSL em `%USERPROFILE%\.wslconfig` (`memory=4GB`);
- SQL Server sozinho pede ~2 GB. Fechar navegador pesado enquanto roda;
- se ficar inviável, considerar trocar o SQL Server por Postgres no AppHost (mais leve). Mas isso
  muda o `UPDLOCK, HOLDLOCK` do Wallet. Seria uma decisão de arquitetura: registrar em ADR.

### 2.3 Frontend

`npm install` ainda não foi rodado em `dracma-web/`. O AppHost sobe o Vite sozinho via `AddNpmApp`.

### 2.4 Debug no VS Code (o que o Rafael quer ver funcionando)

Não existe `.vscode/` no repo. Criar um `launch.json` que rode o `Dracma.AppHost` com o debugger
.NET. Os serviços filhos são processos separados, então é preciso usar a extensão C# Dev Kit
(anexa nos filhos) ou "Attach to Process" no serviço desejado. Ensinar:

1. breakpoint em `HoldFundsConsumer.Consume` → ver o hold sendo criado;
2. breakpoint em `LedgerService` → ver as pernas débito/crédito;
3. dashboard Aspire (`https://localhost:17090`) → trace distribuído do mesmo CorrelationId.

## 3. Roadmap restante (ordem sugerida)

Cada item é um commit (`feat: texto curto`). Não pular os testes.

### Passo A — Destravar o ambiente (2.1 a 2.4)
Pronto quando: `dotnet run --project src/Dracma.AppHost` sobe tudo, login funciona no browser e o
Rafael consegue parar num breakpoint do Wallet.

### Passo B — Dia 4: saga, caminho feliz
1. Endpoint de lance no Gateway (ex.: `POST /api/bids`). Lê `PlayerId`/`AccountId` do JWT e publica
   `BidPlaced` com novo `CorrelationId`.
2. `BidSaga` (MassTransit state machine) no Orchestrator com persistência EF em `orchestratordb` +
   outbox. Estados: `Placed → FundsHeld → AuctionReserved → FundsCaptured → Completed`.
3. Cada transição publica `BidStateChanged`.
4. Hub SignalR no Gateway (`/hubs/bids`) consome `BidStateChanged` e envia pro grupo do jogador.
5. Frontend: botão "dar lance" no detalhe do leilão + **visualizador da saga** (linha do tempo dos
   estados ao vivo). Instalar `@microsoft/signalr`.
6. Testes do Orchestrator com o test harness do MassTransit (caminho feliz).

Pronto quando: dar lance na tela, ver os estados mudando ao vivo e o saldo cair.

### Passo C — Dia 5: compensações, timeouts e chaos
1. Ramos de falha: `FundsRejected` → Failed; `AuctionUnavailable` → `ReleaseFunds`;
   `FundsCaptureFailed` → `ReleaseAuction` + `ReleaseFunds`; `TransferFailed` → `RefundFunds` + `ReleaseAuction`.
2. `X-Chaos` no Gateway: só fora de produção e com role `gamemaster`. Repassar em `ChaosDirective`
   e fazer os consumers obedecerem (`fail-stock`, `fail-capture`, `fail-delivery`, `timeout-*`).
3. Timeouts com `Schedule` do MassTransit (é a "lista de corte" item 2, se apertar).
4. Testes: um por ramo de compensação, provando o rastro no ledger no caso de refund.

### Passo D — Dia 6: Audit
1. Serviços de origem publicam `AuditEntryRecorded` já redigido (redação **na escrita**).
2. Audit consome e grava em `auditdb`. Ninguém consulta o Audit.
3. Testes do `Redactor` em `Dracma.Shared.Tests` (hoje vazio): HMAC estável com mesmo pepper,
   diferente com outro pepper, campo `[Redact]` nunca aparece em claro.

### Passo E — Dia 7: acabamento
1. Paleta parchment no frontend.
2. Criar `docs/decisions.md` (o README já aponta pra ele) ou ADRs em `docs/decisions/`.
3. Página `/ledger` (primeiro item da lista de corte).

## 4. Pendências e inconsistências encontradas

- **Pacotes com vulnerabilidade** (avisos `NU190x` no restore): Aspire 13.5.0 (inclui uma
  **crítica** em `Aspire.Dashboard.Sdk`), `Microsoft.Bcl.Cryptography` 10.0.2,
  `System.Security.Cryptography.Pkcs` 10.0.11, `MessagePack` 2.5.302. Subir patches.
  **Nunca** subir MassTransit pra v9 (é paga).
- `GET /api/wallet/balance/{accountId}` recebe a conta pela URL: verificar se o Gateway impede um
  jogador de ler o saldo de outro (o certo é derivar do JWT).
- `.claude/agents/dracma-frontend.md` ainda fala em "taverna" (o domínio virou casa de leilões) e
  cita libs não instaladas (`motion`, `zustand`, `@microsoft/signalr`).
- `CLAUDE.md` cita o agente `/dotnet-bug-hunter`, que não está em `.claude/agents/`. Hoje o
  equivalente é o `workbench:bug-hunter`.
- `.mcp.json` usa Serena via `uvx`, que não está instalado nesta máquina (sem Python real).

## 5. Ideias de bugs plantados pra treinar debug (depois do Passo B)

Fazer numa branch separada (`treino/bug-N`), um bug por vez, sem contar onde está. Só o sintoma:

| # | Sintoma que o Rafael vê | Onde o bug fica (não contar) | O que ele aprende |
|---|---|---|---|
| 1 | Saldo fica negativo com dois lances rápidos | tirar o `UPDLOCK` do hold | concorrência, lock pessimista |
| 2 | Lance aprovado duas vezes debita em dobro | quebrar a idempotência do consumer | mensagens duplicadas |
| 3 | Refund some do ledger | refund apagando em vez de inverter | compensação vs rollback |
| 4 | Saga trava em `FundsHeld` | evento com `CorrelationId` errado | correlação, traces no Aspire |
| 5 | Tela não atualiza, mas o banco sim | grupo SignalR com nome diferente | front x back, DevTools |
| 6 | Dado sensível aparece em claro na auditoria | `[Redact]` faltando num campo | redação, inspeção de payload |

Pra cada um: reproduzir, formular hipótese antes de olhar o código, confirmar com breakpoint e
trace, e só então corrigir. Fechar com um teste de regressão.
