import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const Navbar: React.FC = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav style={{
      background: 'linear-gradient(135deg, #1a1a2e 0%, #16213e 50%, #0f3460 100%)',
      padding: '0 2rem',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'space-between',
      height: '64px',
      boxShadow: '0 2px 20px rgba(0,0,0,0.3)'
    }}>
      <div style={{ display: 'flex', alignItems: 'center', gap: '2rem' }}>
        <span style={{ color: '#e94560', fontWeight: 'bold', fontSize: '1.4rem' }}>
          🚚 LogiTrack
        </span>
        <Link to="/dashboard" style={{ color: '#a8b2d8', textDecoration: 'none', fontSize: '0.9rem' }}>Dashboard</Link>
        <Link to="/shipments" style={{ color: '#a8b2d8', textDecoration: 'none', fontSize: '0.9rem' }}>Envíos</Link>
        <Link to="/drivers" style={{ color: '#a8b2d8', textDecoration: 'none', fontSize: '0.9rem' }}>Conductores</Link>
        <Link to="/vehicles" style={{ color: '#a8b2d8', textDecoration: 'none', fontSize: '0.9rem' }}>Vehículos</Link>
        <Link to="/reports" style={{ color: '#a8b2d8', textDecoration: 'none', fontSize: '0.9rem' }}>Reportes</Link>
      </div>
      <div style={{ display: 'flex', alignItems: 'center', gap: '1rem' }}>
        <span style={{ color: '#a8b2d8', fontSize: '0.85rem' }}>
          {user?.fullName} — <span style={{ color: '#e94560' }}>{user?.role}</span>
        </span>
        <button onClick={handleLogout} style={{
          background: '#e94560',
          color: 'white',
          border: 'none',
          padding: '0.4rem 1rem',
          borderRadius: '6px',
          cursor: 'pointer',
          fontSize: '0.85rem'
        }}>
          Cerrar sesión
        </button>
      </div>
    </nav>
  );
};

export default Navbar;