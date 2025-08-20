import { useEffect, useMemo, useState } from 'react'
import { PackageList, StatusBadge } from './components/PackageList'
import { PackageDetails } from './components/PackageDetails'
import { CreatePackageModal } from './components/CreatePackageModal'
import { api, PackageItem, PackageStatus } from './lib/api'

export default function App() {
  const [packages, setPackages] = useState<PackageItem[]>([])
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [showCreate, setShowCreate] = useState(false)
  const [trackingFilter, setTrackingFilter] = useState('')
  const [statusFilter, setStatusFilter] = useState<PackageStatus | 'all'>('all')

  const load = async () => {
    const list = await api.list(trackingFilter || undefined, statusFilter === 'all' ? undefined : statusFilter)
    setPackages(list)
  }

  useEffect(() => { load() }, [])

  const filtered = useMemo(() => packages, [packages])

  return (
    <div className="max-w-6xl mx-auto p-6 space-y-6">
      <header className="flex items-center justify-between">
        <h1 className="text-2xl font-bold">Package Tracking</h1>
        <div className="flex gap-2">
          <button className="btn btn-primary" onClick={() => setShowCreate(true)}>Create Package</button>
        </div>
      </header>

      <section className="card space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <input className="input" placeholder="Filter by tracking number..." value={trackingFilter} onChange={e => setTrackingFilter(e.target.value)} />
          <select className="select" value={statusFilter} onChange={e => setStatusFilter(e.target.value as any)}>
            <option value="all">All statuses</option>
            {Object.values(PackageStatus).map(s => <option key={s} value={s}>{s}</option>)}
          </select>
          <div className="flex gap-2">
            <button className="btn btn-primary" onClick={load}>Apply Filters</button>
          </div>
        </div>
        <PackageList items={filtered} onSelect={id => setSelectedId(id)} />
      </section>

      {selectedId && (
        <section className="card">
          <PackageDetails id={selectedId} onStatusChanged={load} />
        </section>
      )}

      {showCreate && <CreatePackageModal onClose={() => { setShowCreate(false); load(); }} />}
    </div>
  )
}