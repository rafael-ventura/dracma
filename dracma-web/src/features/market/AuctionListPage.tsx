import { Link } from 'react-router-dom'
import { useAuctions } from './useAuctions'

export function AuctionListPage() {
  const { data: auctions, isLoading, isError } = useAuctions()

  if (isLoading) {
    return <p className="text-neutral-500">Consultando os leilões em cartaz...</p>
  }

  if (isError) {
    return (
      <p className="rounded-xl bg-red-50 px-4 py-3 text-sm text-red-700">
        Não foi possível carregar o catálogo agora. Tente novamente em instantes.
      </p>
    )
  }

  if (!auctions || auctions.length === 0) {
    return <p className="text-neutral-500">Nenhum leilão em cartaz no momento.</p>
  }

  return (
    <div>
      <h1 className="text-xl font-semibold text-neutral-900">Catálogo de leilões</h1>
      <div className="mt-4 grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {auctions.map((auction) => (
          <Link
            key={auction.id}
            to={`/leiloes/${auction.id}`}
            className="flex flex-col gap-2 rounded-xl border border-neutral-200 bg-white p-4 shadow-sm transition-all duration-200 ease-out hover:border-neutral-400 hover:shadow-md"
          >
            <span className="font-medium text-neutral-900">{auction.itemName}</span>
            <span className="text-sm text-neutral-500">{auction.description}</span>
            <span className="mt-auto text-xs font-medium text-neutral-400">
              {auction.stock} em estoque
            </span>
          </Link>
        ))}
      </div>
    </div>
  )
}
