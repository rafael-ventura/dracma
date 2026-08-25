import { NavLink, Outlet } from 'react-router-dom'
import { useAuth } from '../auth/useAuth'
import { BalanceBadge } from '../features/wallet/BalanceBadge'

export function AppLayout() {
  const { player, logout } = useAuth()

  return (
    <div className="min-h-svh bg-neutral-50">
      <header className="border-b border-neutral-200 bg-white">
        <div className="mx-auto flex max-w-5xl flex-wrap items-center gap-4 px-4 py-3">
          <span className="text-lg font-semibold text-neutral-900">Dracma</span>

          <nav className="flex flex-1 items-center gap-2 text-sm">
            <NavLink
              to="/leiloes"
              className={({ isActive }) =>
                `rounded-xl px-3 py-1.5 transition-all duration-200 ease-out ${
                  isActive ? 'bg-neutral-900 text-white' : 'text-neutral-600 hover:bg-neutral-100'
                }`
              }
            >
              Catálogo
            </NavLink>

            <span
              className="cursor-not-allowed rounded-xl px-3 py-1.5 text-neutral-400"
              title="Chega junto com o visualizador de saga"
            >
              Leilão ao vivo — em breve
            </span>
          </nav>

          <div className="flex items-center gap-3">
            <BalanceBadge />
            <span className="text-sm text-neutral-600">{player?.displayName}</span>
            <button
              type="button"
              onClick={logout}
              className="rounded-xl border border-neutral-300 px-3 py-1.5 text-sm text-neutral-700 transition-all duration-200 ease-out hover:bg-neutral-100"
            >
              Sair
            </button>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-5xl px-4 py-8">
        <Outlet />
      </main>
    </div>
  )
}
