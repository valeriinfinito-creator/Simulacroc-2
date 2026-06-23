import React, { useState } from 'react';
import Navbar from '../components/Navbar';

const Reports: React.FC = () => {
  const [from, setFrom] = useState('');
  const [to, setTo] = useState('');

  const handleDownload = () => {
    let url = 'http://localhost:8003/reports/shipments?';
    if (from) url += `from=${from}&`;
    if (to) url += `to=${to}`;
    window.open(url, '_blank');
  };

  return (
    <div style={{ minHeight: '100vh', background: '#0d1117', color: 'white' }}>
      <Navbar />
      <div style={{ padding: '2rem' }}>
        <h2 style={{ color: '#e2e8f0', marginBottom: '1.5rem' }}>Reportes</h2>
        <div style={{
          background: 'rgba(255,255,255,0.05)',
          border: '1px solid rgba(255,255,255,0.1)',
          borderRadius: '12px', padding: '2rem', maxWidth: '500px'
        }}>
          <h3 style={{ color: '#e2e8f0', marginBottom: '1.5rem' }}>Reporte de envíos (.xlsx)</h3>
          <div style={{ marginBottom: '1rem' }}>
            <label style={{ color: '#a8b2d8', fontSize: '0.85rem', display: 'block', marginBottom: '0.4rem' }}>
              Desde
            </label>
            <input type="date" value={from} onChange={e => setFrom(e.target.value)}
              style={{
                width: '100%', padding: '0.75rem',
                background: 'rgba(255,255,255,0.08)',
                border: '1px solid rgba(255,255,255,0.15)',
                borderRadius: '8px', color: 'white',
                boxSizing: 'border-box' as const
              }}
            />
          </div>
          <div style={{ marginBottom: '1.5rem' }}>
            <label style={{ color: '#a8b2d8', fontSize: '0.85rem', display: 'block', marginBottom: '0.4rem' }}>
              Hasta
            </label>
            <input type="date" value={to} onChange={e => setTo(e.target.value)}
              style={{
                width: '100%', padding: '0.75rem',
                background: 'rgba(255,255,255,0.08)',
                border: '1px solid rgba(255,255,255,0.15)',
                borderRadius: '8px', color: 'white',
                boxSizing: 'border-box' as const
              }}
            />
          </div>
          <button onClick={handleDownload} style={{
            width: '100%', padding: '0.85rem',
            background: 'linear-gradient(135deg, #4ade80, #22c55e)',
            color: '#0d1117', border: 'none',
            borderRadius: '8px', fontSize: '1rem',
            fontWeight: 'bold', cursor: 'pointer'
          }}>
            📥 Descargar Excel
          </button>
        </div>
      </div>
    </div>
  );
};

export default Reports;