export enum PackageStatus {
  Created = "Created",
  Sent = "Sent",
  Returned = "Returned",
  Accepted = "Accepted",
  Canceled = "Canceled",
}

export type PackageItem = {
  id: string
  trackingNumber: string
  senderName: string
  recipientName: string
  status: PackageStatus
  createdAt: string
}

export type PackageDetails = {
  id: string
  trackingNumber: string
  senderName: string
  senderAddress: string
  senderPhone: string
  recipientName: string
  recipientAddress: string
  recipientPhone: string
  status: PackageStatus
  createdAt: string
  history: { status: PackageStatus, timestamp: string }[]
  allowedTransitions: PackageStatus[]
}

const BASE_URL = "http://localhost:5214/api"

async function http<T>(path: string, opts?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, { headers: { "Content-Type": "application/json" }, ...opts })
  if (!res.ok) {
    const msg = await res.text()
    throw new Error(msg || res.statusText)
  }
  return res.status === 204 ? (undefined as any) : await res.json()
}

export const api = {
  async list(tracking?: string, status?: PackageStatus): Promise<PackageItem[]> {
    const params = new URLSearchParams()
    if (tracking) params.set("tracking", tracking)
    if (status) params.set("status", status)
    return await http(`/packages?${params.toString()}`)
  },
  async details(id: string): Promise<PackageDetails> {
    return await http(`/packages/${id}`)
  },
  async create(data: {
    senderName: string
    senderAddress: string
    senderPhone: string
    recipientName: string
    recipientAddress: string
    recipientPhone: string
  }): Promise<{ id: string, trackingNumber: string }> {
    return await http(`/packages`, { method: "POST", body: JSON.stringify(data) })
  },
  async updateStatus(id: string, newStatus: PackageStatus): Promise<void> {
    await http(`/packages/${id}/status`, { method: "POST", body: JSON.stringify({ newStatus }) })
  }
}