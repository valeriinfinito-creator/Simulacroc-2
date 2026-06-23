import React, { useEffect, useState } from 'react';
import api from '../services/api';
import Navbar from '../components/Navbar';

const Drivers: React.FC = () => {
  const [drivers, setDrivers] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get('/drivers')
      .then(res => setDrivers(res.data))
      .catch(() => setDrivers([]))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div style={{ minHeight: '100vh', background: '#0d1117', color: 'white' }}>
      <Navbar />
      <div style={{ padding: '2rem' }}>
        <h2 style={{ color: '#e2e8f0', marginBottom: '1.5rem' }}>Gestión de Conductores</h2>
        <div style={{
          background: 'rgba(255,255,255,0.05)',
          border: '1px solid rgba(255,255,255,0.1)',
          borderRadius: '12px', overflow: 'hidden'
        }}>
          <div style={{ padding: '1rem 1.5rem', borderBottom: '1px solid rgba(255,255,255,0.1)' }}>
            <h3 style={{ color: '#e2e8f0', margin: 0 }}>Conductores registrados ({drivers.length})</h3>
          </div>
          {loading ? (
            <p style={{ color: '#a8b2d8', padding: '2rem' }}>Cargando...</p>
          ) : (
            <table style={{ width: '100%', borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ background: 'rgba(255,255,255,0.05)' }}>
                  {['Nombre', 'Email', 'Licencia', 'Teléfono', 'Disponible', 'Activo', 'Entregas'].map(h => (
                    <th key={h} style={{ padding: '0.75rem 1rem', textAlign: 'left', color: '#a8b2d8', fontSize: '0.8rem', fontWeight: 600 }}>{h}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {drivers.length === 0 ? (
                  <tr><td colSpan={7} style={{ padding: '2rem', textAlign: 'center', color: '#a8b2d8' }}>No hay conductores registrados</td></tr>
                ) : drivers.map(d => (
                  <tr key={d.id} style={{ borderTop: '1px solid rgba(255,255,255,0.05)' }}>
                    <td style={{ padding: '0.75rem 1rem', color: '#e2e8f0' }}>{d.fullName}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#a8b2d8', fontSize: '0.85rem' }}>{d.email}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#a8b2d8', fontSize: '0.85rem' }}>{d.licenseNumber}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#a8b2d8', fontSize: '0.85rem' }}>{d.phone}</td>
                    <td style={{ padding: '0.75rem 1rem' }}>
                      <span style={{ color: d.isAvailable ? '#4ade80' : '#f87171' }}>
                        {d.isAvailable ? '✅ Sí' : '❌ No'}
                      </span>
                    </td>
                    <td style={{ padding: '0.75rem 1rem' }}>
                      <span style={{ color: d.isActive ? '#4ade80' : '#f87171' }}>
                        {d.isActive ? '✅ Activo' : '❌ Inactivo'}
                      </span>
                    </td>
                    <td style={{ padding: '0.75rem 1rem', color: '#60a5fa' }}>{d.totalDeliveries}</td>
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

export default Drivers;