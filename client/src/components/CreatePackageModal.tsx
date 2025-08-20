import { useState } from 'react'
import { api } from '../lib/api'

export function CreatePackageModal({ onClose }: { onClose: () => void }) {
  const [form, setForm] = useState({
    senderName: '',
    senderAddress: '',
    senderPhone: '',
    recipientName: '',
    recipientAddress: '',
    recipientPhone: '',
  })
  const [loading, setLoading] = useState(false)

  const submit = async (e: React.FormEvent) => {
    e.preventDefault()
    setLoading(true)
    try {
      const res = await api.create(form)
      alert(`Created. Tracking #: ${res.trackingNumber}`)
      onClose()
    } catch (e: any) {
      alert(e.message || 'Failed to create')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="modal-backdrop">
      <div className="modal">
        <h3 className="text-lg font-semibold mb-4">Create Package</h3>
        <form onSubmit={submit} className="space-y-3">
          {Object.entries(form).map(([key, value]) => (
            <div key={key}>
              <label className="block text-sm mb-1 capitalize">{key.replace(/([A-Z])/g, ' $1')}</label>
              <input className="input" value={value} onChange={e => setForm({ ...form, [key]: e.target.value })} required />
            </div>
          ))}
          <div className="flex justify-end gap-2 pt-2">
            <button type="button" className="btn" onClick={onClose}>Cancel</button>
            <button disabled={loading} type="submit" className="btn btn-primary">{loading ? 'Creating...' : 'Create'}</button>
          </div>
        </form>
      </div>
    </div>
  )
}