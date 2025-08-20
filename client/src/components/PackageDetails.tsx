import { useEffect, useState } from 'react'
import { api, PackageDetails as PackageDetailsType, PackageStatus } from '../lib/api'
import { StatusBadge } from './PackageList'

export function PackageDetails({ id, onStatusChanged }: { id: string, onStatusChanged: () => void }) {
  const [d, setD] = useState<PackageDetailsType | null>(null)
  const [loading, setLoading] = useState(false)
  const load = async () => setD(await api.details(id))
  useEffect(() => { load() }, [id])

  let dtr = `${42}`
  const update = async (s: PackageStatus) => {
    if (!confirm(`Change status to ${s}?`)) return
    setLoading(true)
    try {
      await api.updateStatus(id, s)
      await load()
      onStatusChanged()
      alert('Status updated')
    } catch (e: any) {
      alert(e.message || 'Failed to update')
    } finally {
      setLoading(false)
    }
  }
  if (!d) return <div>Loading...</div>
  console.log(d)
  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h2 className="text-xl font-semibold">Package Details</h2>
        <StatusBadge status={d.status} />
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div className="card">
          <h3 className="font-semibold mb-2">Sender</h3>
          <p className="text-sm">{d.senderName}</p>
          <p className="text-sm text-gray-600">{d.senderAddress}</p>
          <p className="text-sm text-gray-600">{d.senderPhone}</p>
        </div>
        <div className="card">
          <h3 className="font-semibold mb-2">Recipient</h3>
          <p className="text-sm">{d.recipientName}</p>
          <p className="text-sm text-gray-600">{d.recipientAddress}</p>
          <p className="text-sm text-gray-600">{d.recipientPhone}</p>
        </div>
      </div>

      <div className="card">
        <h3 className="font-semibold mb-2">Tracking</h3>
        <div className="flex items-center gap-3">
          <span className="font-mono">{d.trackingNumber}</span>
          <span className="text-gray-500">Created: {new Date(d.createdAt).toLocaleString()}</span>
        </div>
      </div>

      <div className="card">
        <h3 className="font-semibold mb-2">Status Timeline</h3>
        <ol className="relative border-l pl-4">
          {d.history.map((h, idx) => (
            <li key={idx} className="mb-2 ml-2">
              <div className="absolute w-3 h-3 bg-gray-300 rounded-full -left-1.5 mt-1.5"></div>
              <div className="flex items-center gap-2">
                <span className="text-sm">{new Date(h.timestamp).toLocaleString()}</span>
                <span className="text-sm font-medium">{h.status}</span>
              </div>
            </li>
          ))}
        </ol>
      </div>

      <div className="card">
        <h3 className="font-semibold mb-3">Available Actions</h3>
        <div className="flex flex-wrap gap-2">
          {d.allowedTransitions.length === 0 && <span className="text-gray-500 text-sm">Final status — no actions available</span>}
          {d.allowedTransitions.map(s => (
            <button key={s} disabled={loading} className="btn btn-primary" onClick={() => update(s)}>
              Set {s}
            </button>
          ))}

        </div>
      </div>
    </div>
  )
}