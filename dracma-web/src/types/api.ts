export interface Player {
  id: string
  displayName: string
  role: string
  accountId: string
}

export interface LoginResponse {
  token: string
  expiresIn: number
  player: Player
}

export interface WalletBalance {
  accountId: string
  available: number
}

export interface AuctionSummary {
  id: string
  itemName: string
  description: string
  stock: number
  isActive: boolean
}

export interface AuctionDetail {
  id: string
  itemName: string
  description: string
  available: number
}
