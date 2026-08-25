import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

/**
 * Resolve a URL do Gateway.
 *
 * Quando o Aspire sobe este app com `AddNpmApp`, ele injeta variáveis de
 * service discovery no processo Node (ex.: `services__gateway__http__0`).
 * Elas NÃO chegam ao código do browser (só `import.meta.env.VITE_*` chega
 * lá) — por isso a resolução acontece aqui, em tempo de config, e vira um
 * proxy de dev. O código React só fala com caminhos relativos (`/api/...`,
 * `/auth/...`), sem se preocupar com CORS ou URL absoluta.
 *
 * Rodando o Vite fora do Aspire (`npm run dev` direto em `dracma-web/`),
 * cai no Gateway local padrão (ver `src/Dracma.Gateway/Properties/launchSettings.json`).
 */
function resolveGatewayUrl(): string {
  return (
    process.env.services__gateway__https__0 ??
    process.env.services__gateway__http__0 ??
    'http://localhost:5080'
  )
}

const gatewayUrl = resolveGatewayUrl()
const port = process.env.PORT ? Number(process.env.PORT) : 5173

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port,
    proxy: {
      '/api': { target: gatewayUrl, changeOrigin: true, secure: false },
      '/auth': { target: gatewayUrl, changeOrigin: true, secure: false },
    },
  },
})
