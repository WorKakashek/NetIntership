import { PackageItem, PackageStatus } from '../lib/api'

export function StatusBadge({ status }: { status: PackageStatus }) {
  const cls = {
    Created: 'badge-created',
    Sent: 'badge-sent',
    Returned: 'badge-returned',
    Accepted: 'badge-accepted',
    Canceled: 'badge-canceled',
  }[status]
  return <span className={`badge ${cls}`}>{status}</span>
}

export function PackageList({ items, onSelect }: { items: PackageItem[], onSelect: (id: string) => void }) {
  return (
    <div className="overflow-x-auto">
      <table className="min-w-full text-sm">
        <thead>
          <tr className="text-left text-gray-500">
            <th className="p-2">Tracking #</th>
            <th className="p-2">Sender</th>
            <th className="p-2">Recipient</th>
            <th className="p-2">Status</th>
            <th className="p-2">Created</th>
            <th className="p-2">Actions</th>
          </tr>
        </thead>
        <tbody>
          {items.map(it => (
            <tr key={it.id} className="border-t">
              <td className="p-2 font-mono">{it.trackingNumber}</td>
              <td className="p-2">{it.senderName}</td>
              <td className="p-2">{it.recipientName}</td>
              <td className="p-2"><StatusBadge status={it.status} /></td>
              <td className="p-2">{new Date(it.createdAt).toLocaleString()}</td>
              <td className="p-2">
                <button className="btn btn-primary" onClick={() => onSelect(it.id)}>Open</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}