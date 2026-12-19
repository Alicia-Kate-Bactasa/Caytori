// Typed client for the Caytori ASP.NET API (see backend/Caytori.Api/Controllers/TicketsController.cs)

const BASE = import.meta.env.VITE_API_URL ?? "http://localhost:5154"

export interface ApiTicket {
  id: string
  companyId: string
  subject: string
  description: string
  reporterId: string
  assigneeId: string | null
  department: string | null
  category: string
  priority: "Low" | "Medium" | "High" | "Critical"
  status: "OPEN" | "IN_PROGRESS" | "RESOLVED" | "CLOSED"
  createdAt: string
  updatedAt: string
  resolvedAt: string | null
  comments?: { id: string; authorId: string; body: string; createdAt: string }[]
  activity?: { id: string; actorId: string | null; action: string; createdAt: string }[]
}

async function req<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE}${path}`, {
    ...init,
    headers: { "Content-Type": "application/json", ...init?.headers },
  })
  if (!res.ok) throw new Error((await res.text()) || `Request failed (${res.status})`)
  return res.json() as Promise<T>
}

export const ticketsApi = (companyId: string) => {
  const root = `/api/companies/${companyId}/tickets`
  return {
    list: (q: { status?: string; assigneeId?: string; reporterId?: string } = {}) =>
      req<ApiTicket[]>(`${root}?${new URLSearchParams(q as Record<string, string>)}`),
    get: (id: string) => req<ApiTicket>(`${root}/${id}`),
    create: (b: { subject: string; description?: string; reporterId: string; department?: string; category: string; priority: string }) =>
      req<ApiTicket>(root, { method: "POST", body: JSON.stringify(b) }),
    update: (id: string, b: { status?: string; assigneeId?: string; priority?: string; actorId?: string }) =>
      req<ApiTicket>(`${root}/${id}`, { method: "PATCH", body: JSON.stringify(b) }),
    comment: (id: string, b: { authorId: string; body: string }) =>
      req(`${root}/${id}/comments`, { method: "POST", body: JSON.stringify(b) }),
  }
}
