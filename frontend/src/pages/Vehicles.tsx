import React, { useEffect, useState } from 'react';
import api from '../services/api';
import Navbar from '../components/Navbar';

const Vehicles: React.FC = () => {
  const [vehicles, setVehicles] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get('/vehicles')
      .then(res => setVehicles(res.data))
      .catch(() => setVehicles([]))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div style={{ minHeight: '100vh', background: '#0d1117', color: 'white' }}>
      <Navbar />
      <div style={{ padding: '2rem' }}>
        <h2 style={{ color: '#e2e8f0', marginBottom: '1.5rem' }}>Gestión de Vehículos</h2>
        <div style={{
          background: 'rgba(255,255,255,0.05)',
          border: '1px solid rgba(255,255,255,0.1)',
          borderRadius: '12px', overflow: 'hidden'
        }}>
          <div style={{ padding: '1rem 1.5rem', borderBottom: '1px solid rgba(255,255,255,0.1)' }}>
            <h3 style={{ color: '#e2e8f0', margin: 0 }}>Vehículos registrados ({vehicles.length})</h3>
          </div>
          {loading ? (
            <p style={{ color: '#a8b2d8', padding: '2rem' }}>Cargando...</p>
          ) : (
            <table style={{ width: '100%', borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ background: 'rgba(255,255,255,0.05)' }}>
                  {['Placa', 'Marca', 'Modelo', 'Año', 'Capacidad (kg)', 'Próximo mantenimiento'].map(h => (
                    <th key={h} style={{ padding: '0.75rem 1rem', textAlign: 'left', color: '#a8b2d8', fontSize: '0.8rem', fontWeight: 600 }}>{h}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {vehicles.length === 0 ? (
                  <tr><td colSpan={6} style={{ padding: '2rem', textAlign: 'center', color: '#a8b2d8' }}>No hay vehículos registrados</td></tr>
                ) : vehicles.map(v => (
                  <tr key={v.id} style={{ borderTop: '1px solid rgba(255,255,255,0.05)' }}>
                    <td style={{ padding: '0.75rem 1rem', color: '#60a5fa', fontWeight: 600 }}>{v.plate}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#e2e8f0' }}>{v.brand}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#a8b2d8' }}>{v.model}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#a8b2d8' }}>{v.year}</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#4ade80' }}>{v.maxCapacityKg} kg</td>
                    <td style={{ padding: '0.75rem 1rem', color: '#fbbf24', fontSize: '0.85rem' }}>
                      {v.nextMaintenanceDate ? new Date(v.nextMaintenanceDate).toLocaleDateString('es-CO') : '—'}
                    </td>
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

export default Vehicles;