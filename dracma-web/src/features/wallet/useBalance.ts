import { useQuery } from '@tanstack/react-query'
import { api } from '../../lib/httpClient'
import type { WalletBalance } from '../../types/api'

export function useBalance(accountId: string) {
  return useQuery({
    queryKey: ['wallet', 'balance', accountId],
    queryFn: () => api.get<WalletBalance>(`/api/wallet/balance/${accountId}`),
    enabled: accountId.length > 0,
  })
}
