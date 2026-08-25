/**
 * Cliente HTTP fino sobre `fetch`. Fala só em caminhos relativos
 * (`/api/...`, `/auth/...`) — o proxy do Vite (ver `vite.config.ts`) cuida
 * de rotear pro Gateway certo, então não há CORS nem URL absoluta aqui.
 */

export class ApiError extends Error {
  status: number

  constructor(status: number, message: string) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

let authToken: string | null = null

/** Atualiza o token anexado em `Authorization: Bearer` das próximas chamadas. */
export function setAuthToken(token: string | null): void {
  authToken = token
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const headers = new Headers(init?.headers)
  headers.set('Content-Type', 'application/json')
  if (authToken) {
    headers.set('Authorization', `Bearer ${authToken}`)
  }

  const response = await fetch(path, { ...init, headers })

  if (!response.ok) {
    throw new ApiError(response.status, `Falha ao chamar ${path} (status ${response.status})`)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}

export const api = {
  get: <T>(path: string): Promise<T> => request<T>(path),
  post: <T>(path: string, body?: unknown): Promise<T> =>
    request<T>(path, {
      method: 'POST',
      body: body === undefined ? undefined : JSON.stringify(body),
    }),
}
