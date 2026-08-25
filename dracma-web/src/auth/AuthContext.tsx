import { createContext, useCallback, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { setAuthToken } from '../lib/httpClient'
import type { Player } from '../types/api'

const STORAGE_KEY = 'dracma.session'

export interface Session {
  token: string
  player: Player
}

export interface AuthContextValue {
  player: Player | null
  isAuthenticated: boolean
  login: (session: Session) => void
  logout: () => void
}

// Decisão de escopo (side project de portfólio): a sessão fica em
// localStorage pra sobreviver a um refresh de página. Não há refresh token
// — quando o JWT expirar (15 min), o jogador precisa logar de novo.
function readStoredSession(): Session | null {
  const raw = localStorage.getItem(STORAGE_KEY)
  if (!raw) return null

  try {
    return JSON.parse(raw) as Session
  } catch {
    return null
  }
}

const initialSession = readStoredSession()
setAuthToken(initialSession?.token ?? null)

export const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(initialSession)

  const login = useCallback((newSession: Session) => {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(newSession))
    setAuthToken(newSession.token)
    setSession(newSession)
  }, [])

  const logout = useCallback(() => {
    localStorage.removeItem(STORAGE_KEY)
    setAuthToken(null)
    setSession(null)
  }, [])

  const value = useMemo<AuthContextValue>(
    () => ({
      player: session?.player ?? null,
      isAuthenticated: session !== null,
      login,
      logout,
    }),
    [session, login, logout],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
