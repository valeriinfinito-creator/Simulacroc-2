import React, { useEffect, useState } from 'react';
import api from '../services/api';
import Navbar from '../components/Navbar';

const statusColor: Record<string, string> = {
  Pending: '#fbbf24',
  Assigned: '#60a5fa',
  InTransit: '#a78bfa',
  Delivered: '#4ade80',
  Failed: '#f87171',
  Cancelled: '#9ca3af',
  PendingReview: '#fb923c',
};

const Shipments: React.FC = () => {
  const [shipments, setShipments] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [tracking, setTracking] = useState('');
  const [found, setFound] = useState<any>(null);

  useEffect(() => {
    api.get('/shipments')
      .then(res => setShipments(res.data))
      .catch(() => setShipments([]))
      .finally(() => setLoading(false));
  }, []);

  const handleTrack = async () => {
    if (!tracking) return;
    try {
      const res = await api.get(`/shipments/tracking/${tracking}`);
      setFound(res.data);
    } catch {
      setFound(null);
      alert('Envío no encontrado');
    }
  };

  return (
    <div style={{ minHeight: '100vh', background: '#0d1117', color: 'white' }}>
      <Navbar />
      <div style={{ padding: '2rem' }}>
        <h2 style={{ color: '#e2e8f0', marginBottom: '1.5rem' }}>Gestión de Envíos</h2>

        <div style={{
          background: 'rgba(255,255,255,0.05)',
          border: '1px solid rgba(255,255,255,0.1)',
          borderRadius: '12px',
          padding: '1.5rem',
          marginBottom: '2rem'
        }}>
          <h3 style={{ color: '#e2e8f0', marginBottom: '1rem' }}>Rastrear envío</h3>
          <div style={{ display: 'flex', gap: '1rem' }}>
            <input
              value={tracking}
              onChange={e => setTracking(e.target.value)}
              placeholder="Número de guía (ej: LT-202406220001-1234)"
              style={{
                flex: 1, padding: '0.75rem',
                background: 'rgba(255,255,255,0.08)',
                border: '1px solid rgba(255,255,255,0.15)',
                borderRadius: '8px', color: 'white', fontSize: '0.95rem'
              }}
            />
            <button onClick={handleTrack} style={{
              padding: '0.75rem 1.5rem',
              background: '#e94560', color: 'white',
              border: 'none', borderRadius: '8px', cursor: 'pointer'
            }}>
              Rastrear
            </button>
          </div>
          {found && (
            <div style={{
              marginTop: '1rem', padding: '1rem',
              background: 'rgba(74,222,128,0.1)',
              border: '1px solid rgba(74,222,128,0.3)',
              borderRadius: '8px'
            }}>
              <p style={{ margin: '0.25rem 0', color: '#4ade80' }}>✅ Guía: {found.trackingNumber}</p>
              <p style={{ margin: '0.25rem 0', color: '#a8b2d8' }}>Estado: {found.status}</p>
              <p style={{ margin: '0.25rem 0', color: '#a8b2d8' }}>Cliente: {found.clientName}</p>
              <p style={{ margin: '0.25rem 0', color: '#a8b2d8' }}>Ruta: {found.originAddress} → {found.destinationAddress}</p>
            </div>
          )}
        </div>

        <div style={{
          background: 'rgba(255,255,255,0.05)',
          border: '1px solid rgba(255,255,255,0.1)',
          borderRadius: '12px',
          overflow: 'hidden'
        }}>
          <div style={{ padding: '1rem 1.5rem', borderBottom: '1px solid rgba(255,255,255,0.1)' }}>
            <h3 style={{ color: '#e2e8f0', margin: 0 }}>Todos los envíos ({shipments.length})</h3>
          </div>
          {loading ? (
            <p style={{ color: '#a8b2d8', padding: '2rem' }}>Cargando...</p>
          ) : (
            <table style={{ width: '100%', borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ background: 'rgba(255,255,255,0.05)' }}>
                  {['Guía', 'Cliente', 'Conductor', 'Origen → Destino', 'Estado', 'Prioridad', 'Costo'].map(h => (
                    <th key={h} style={{ padding: '0.75rem 1rem', textAlign: 'left', color: '#a8b2d8', fontSize: '0.8rem', fontWeight: 600 }}>{h}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {shipments.length === 0 ? (
                  <tr><td colSpan={7} style={{ padding: '2rem', textAlign: 'center', color: '#a8b2d8' }}>No hay envíos registrados</td></tr>
                ) : shipments.map(s => (
                  <tr key={s.id} style={{ borderTop: '1px solid rgba(255,255,255,0.05)' }}>
                    <td style={{ padding: '0.75rem 1rem', color: '#60a5fa', fontSize: '0.85rem' }}>{s.trackingNumber}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#e2e8f0', fontSize: '0.85rem' }}>{s.clientName}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#a8b2d8', fontSize: '0.85rem' }}>{s.driverName ?? '—'}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#a8b2d8', fontSize: '0.8rem' }}>{s.originAddress} → {s.destinationAddress}</td>
                    <td style={{ padding: '0.75rem 1rem' }}>
                      <span style={{
                        background: `${statusColor[s.status]}22`,
                        color: statusColor[s.status],
                        padding: '0.2rem 0.6rem',
                        borderRadius: '20px',
                        fontSize: '0.75rem',
                        fontWeight: 600
                      }}>{s.status}</span>
                    </td>
                    <td style={{ padding: '0.75rem 1rem', color: '#a8b2d8', fontSize: '0.85rem' }}>{s.priority}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#4ade80', fontSize: '0.85rem' }}>${s.cost}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </div>
  );
};

export default Shipments;