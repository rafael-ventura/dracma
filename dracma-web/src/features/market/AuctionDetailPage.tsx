import { Link, useParams } from 'react-router-dom'
import { ApiError } from '../../lib/httpClient'
import { useAuctionDetail } from './useAuctionDetail'

export function AuctionDetailPage() {
  const { auctionId } = useParams<{ auctionId: string }>()
  const { data: auction, isLoading, isError, error } = useAuctionDetail(auctionId ?? '')

  const backLink = (
    <Link to="/leiloes" className="text-sm text-neutral-500 underline-offset-2 hover:underline">
      &larr; Voltar ao catálogo
    </Link>
  )

  if (isLoading) {
    return <p className="text-neutral-500">Carregando detalhes do leilão...</p>
  }

  if (isError) {
    const notFound = error instanceof ApiError && error.status === 404
    return (
      <div className="flex flex-col gap-3">
        {backLink}
        <p className="rounded-xl bg-red-50 px-4 py-3 text-sm text-red-700">
          {notFound
            ? 'Esse leilão não existe ou já foi encerrado.'
            : 'Não foi possível carregar este leilão agora.'}
        </p>
      </div>
    )
  }

  if (!auction) {
    return null
  }

  return (
    <div className="flex flex-col gap-4">
      {backLink}
      <div className="rounded-xl border border-neutral-200 bg-white p-6 shadow-sm">
        <h1 className="text-xl font-semibold text-neutral-900">{auction.itemName}</h1>
        <p className="mt-2 text-neutral-600">{auction.description}</p>
        <p className="mt-4 text-sm font-medium text-neutral-500">
          {auction.available} disponível(is) para lance
        </p>
      </div>
    </div>
  )
}
