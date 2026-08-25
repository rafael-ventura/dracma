import { useMutation } from '@tanstack/react-query'
import { useState } from 'react'
import type { FormEvent } from 'react'
import { Navigate, useLocation, useNavigate } from 'react-router-dom'
import { ApiError, api } from '../lib/httpClient'
import type { LoginResponse } from '../types/api'
import { useAuth } from './useAuth'

interface LocationState {
  from?: { pathname: string }
}

export function LoginPage() {
  const { isAuthenticated, login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')

  const loginMutation = useMutation({
    mutationFn: (credentials: { username: string; password: string }) =>
      api.post<LoginResponse>('/auth/login', credentials),
    onSuccess: (data) => {
      login({ token: data.token, player: data.player })
      const state = location.state as LocationState | null
      navigate(state?.from?.pathname ?? '/', { replace: true })
    },
  })

  if (isAuthenticated) {
    return <Navigate to="/" replace />
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    loginMutation.mutate({ username, password })
  }

  const errorMessage =
    loginMutation.error instanceof ApiError && loginMutation.error.status === 401
      ? 'Usuário ou senha incorretos. Confira as credenciais e tente de novo.'
      : loginMutation.isError
        ? 'Não foi possível entrar agora. Tente novamente em instantes.'
        : null

  return (
    <div className="flex min-h-svh items-center justify-center bg-neutral-50 px-4">
      <div className="w-full max-w-sm rounded-xl border border-neutral-200 bg-white p-8 shadow-sm">
        <h1 className="text-2xl font-semibold text-neutral-900">Dracma</h1>
        <p className="mt-1 text-sm text-neutral-500">Entre para acessar a casa de leilões</p>

        <form className="mt-6 flex flex-col gap-4" onSubmit={handleSubmit}>
          <label className="flex flex-col gap-1 text-sm text-neutral-700">
            Usuário
            <input
              className="rounded-xl border border-neutral-300 px-3 py-2 text-neutral-900 outline-none transition-all duration-200 ease-out focus:border-neutral-500"
              type="text"
              value={username}
              onChange={(event) => setUsername(event.target.value)}
              autoComplete="username"
              required
            />
          </label>

          <label className="flex flex-col gap-1 text-sm text-neutral-700">
            Senha
            <input
              className="rounded-xl border border-neutral-300 px-3 py-2 text-neutral-900 outline-none transition-all duration-200 ease-out focus:border-neutral-500"
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              autoComplete="current-password"
              required
            />
          </label>

          {errorMessage && (
            <p className="rounded-xl bg-red-50 px-3 py-2 text-sm text-red-700">{errorMessage}</p>
          )}

          <button
            type="submit"
            disabled={loginMutation.isPending}
            className="mt-2 rounded-xl bg-neutral-900 px-4 py-2 font-medium text-white transition-all duration-200 ease-out hover:bg-neutral-700 disabled:cursor-not-allowed disabled:opacity-50"
          >
            {loginMutation.isPending ? 'Entrando...' : 'Entrar'}
          </button>
        </form>

        <p className="mt-6 text-xs text-neutral-400">
          Teste com <code>rafa / senha123</code> ou <code>leiloeiro / mestre123</code>
        </p>
      </div>
    </div>
  )
}
