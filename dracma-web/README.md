# dracma-web

Frontend do Dracma — casa de leilões distribuída. React 19 + Vite + TypeScript + Tailwind v4 + TanStack Query.

Login, saldo em dracmas do jogador logado e catálogo de leilões. Sem SignalR e sem visualizador de saga ainda — isso é
tema do Dia 4 do roadmap (`../CLAUDE.md`), quando o Orchestrator existir. A estética "parchment/fantasia" fica pro
Dia 7; hoje o visual é neutro e funcional de propósito.

## Rodando via Aspire (recomendado)

O `Dracma.AppHost` já referencia este projeto (`AddNpmApp("web", "../../dracma-web", "dev")`). Basta rodar o AppHost —
o Aspire injeta a URL do Gateway via service discovery e sobe o Vite na porta que ele escolher.

## Rodando standalone (fora do Aspire)

```bash
cd dracma-web
npm install
npm run dev
```

Sem as variáveis de service discovery do Aspire, o proxy de dev (configurado em `vite.config.ts`) cai no Gateway
local padrão: `http://localhost:5080` (veja `../src/Dracma.Gateway/Properties/launchSettings.json`). Suba o Gateway
(e os serviços dos quais ele depende) separadamente antes de testar login/saldo/catálogo.

## Como o proxy funciona

O código React só chama caminhos relativos (`/api/wallet/...`, `/auth/login`). O `vite.config.ts` resolve a URL do
Gateway em tempo de config (via `process.env`, nunca exposto ao browser) e faz proxy de `/api` e `/auth` pra lá —
evita CORS e URL absoluta espalhada pelo código do cliente.

## Login de teste (seed do Gateway)

- `rafa / senha123` — role `player`
- `leiloeiro / mestre123` — role `gamemaster`

## Limitações conhecidas

- Token JWT expira em 15 min e não há refresh token — ao expirar, é preciso logar de novo (gap conhecido do backend).
- Token e dados do player ficam em `localStorage` (decisão consciente de escopo pra este side project; não é o
  padrão recomendado para produção).
- Sem SignalR / visualizador de saga em tempo real — o item de nav "Leilão ao vivo" é só um placeholder até o Dia 4.
