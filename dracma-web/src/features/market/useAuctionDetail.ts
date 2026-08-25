import { useQuery } from '@tanstack/react-query'
import { api } from '../../lib/httpClient'
import type { AuctionDetail } from '../../types/api'

export function useAuctionDetail(auctionId: string) {
  return useQuery({
    queryKey: ['market', 'auctions', auctionId],
    queryFn: () => api.get<AuctionDetail>(`/api/market/auctions/${auctionId}`),
    enabled: auctionId.length > 0,
  })
}
