import React, { useEffect, useState } from 'react';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts';
import api from '../services/api';
import Navbar from '../components/Navbar';

const Dashboard: React.FC = () => {
  const [data, setData] = useState<any>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.get('/dashboard/operational')
      .then(res => setData(res.data))
      .catch(() => setData(null))
      .finally(() => setLoading(false));
  }, []);

  const cardStyle = {
    background: 'rgba(255,255,255,0.05)',
    border: '1px solid rgba(255,255,255,0.1)',
    borderRadius: '12px',
    padding: '1.5rem',
    flex: 1
  };

  const statStyle = (color: string) => ({
    ...cardStyle,
    borderTop: `3px solid ${color}`
  });

  return (
    <div style={{ minHeight: '100vh', background: '#0d1117', color: 'white' }}>
      <Navbar />
      <div style={{ padding: '2rem' }}>
        <h2 style={{ color: '#e2e8f0', marginBottom: '1.5rem' }}>Dashboard Operativo</h2>

        {loading ? (
          <p style={{ color: '#a8b2d8' }}>Cargando...</p>
        ) : (
          <>
            <div style={{ display: 'flex', gap: '1rem', marginBottom: '2rem', flexWrap: 'wrap' }}>
              <div style={statStyle('#4ade80')}>
                <p style={{ color: '#a8b2d8', margin: 0, fontSize: '0.85rem' }}>Entregas realizadas</p>
                <h3 style={{ margin: '0.5rem 0 0', fontSize: '2rem', color: '#4ade80' }}>
                  {data?.totalDelivered ?? 0}
                </h3>
              </div>
              <div style={statStyle('#60a5fa')}>
                <p style={{ color: '#a8b2d8', margin: 0, fontSize: '0.85rem' }}>Pendientes</p>
                <h3 style={{ margin: '0.5rem 0 0', fontSize: '2rem', color: '#60a5fa' }}>
                  {data?.totalPending ?? 0}
                </h3>
              </div>
              <div style={statStyle('#f87171')}>
                <p style={{ color: '#a8b2d8', margin: 0, fontSize: '0.85rem' }}>Retrasadas</p>
                <h3 style={{ margin: '0.5rem 0 0', fontSize: '2rem', color: '#f87171' }}>
                  {data?.totalDelayed ?? 0}
                </h3>
              </div>
              <div style={statStyle('#fbbf24')}>
                <p style={{ color: '#a8b2d8', margin: 0, fontSize: '0.85rem' }}>Incidencias</p>
                <h3 style={{ margin: '0.5rem 0 0', fontSize: '2rem', color: '#fbbf24' }}>
                  {data?.totalIncidents ?? 0}
                </h3>
              </div>
              <div style={statStyle('#a78bfa')}>
                <p style={{ color: '#a8b2d8', margin: 0, fontSize: '0.85rem' }}>Tiempo promedio</p>
                <h3 style={{ margin: '0.5rem 0 0', fontSize: '1.5rem', color: '#a78bfa' }}>
                  {Math.round(data?.averageDeliveryTimeMinutes ?? 0)} min
                </h3>
              </div>
            </div>

            {data?.topDrivers?.length > 0 && (
              <div style={{ ...cardStyle, marginBottom: '2rem' }}>
                <h3 style={{ color: '#e2e8f0', marginBottom: '1rem' }}>Top Conductores</h3>
                <ResponsiveContainer width="100%" height={250}>
                  <BarChart data={data.topDrivers}>
                    <CartesianGrid strokeDasharray="3 3" stroke="rgba(255,255,255,0.1)" />
                    <XAxis dataKey="driverName" stroke="#a8b2d8" fontSize={12} />
                    <YAxis stroke="#a8b2d8" fontSize={12} />
                    <Tooltip contentStyle={{ background: '#1a1a2e', border: 'none', borderRadius: '8px' }} />
                    <Bar dataKey="deliveriesCompleted" fill="#e94560" radius={[4, 4, 0, 0]} name="Entregas" />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
};

export default Dashboard;