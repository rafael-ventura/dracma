import { useAuth } from '../../auth/useAuth'
import { useBalance } from './useBalance'

export function BalanceBadge() {
  const { player } = useAuth()
  const { data, isLoading, isError } = useBalance(player?.accountId ?? '')

  if (!player) {
    return null
  }

  return (
    <span className="rounded-xl bg-amber-50 px-3 py-1.5 text-sm font-medium whitespace-nowrap text-amber-800 transition-all duration-200 ease-out">
      {isLoading && 'Consultando sua bolsa...'}
      {isError && 'Não foi possível ver sua bolsa agora'}
      {data && `Sua bolsa tem ${data.available} dracmas`}
    </span>
  )
}
