import { useQuery } from '@tanstack/react-query'
import { api } from '../../lib/httpClient'
import type { AuctionSummary } from '../../types/api'

export function useAuctions() {
  return useQuery({
    queryKey: ['market', 'auctions'],
    queryFn: () => api.get<AuctionSummary[]>('/api/market/auctions'),
  })
}
