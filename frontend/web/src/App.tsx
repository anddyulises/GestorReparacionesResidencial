import { BrowserRouter, NavLink, Navigate, Route, Routes } from 'react-router-dom';
import Panel from './pages/Panel';
import Solicitudes from './pages/Solicitudes';
import SolicitudDetalle from './pages/SolicitudDetalle';
import Residentes from './pages/Residentes';
import Tecnicos from './pages/Tecnicos';

export default function App() {
  return (
    <BrowserRouter>
      <div className="app">
        <aside className="lateral">
          <div className="marca">
            <svg viewBox="0 0 32 32" width="30" height="30" aria-hidden><rect width="32" height="32" rx="7" fill="#fff" opacity=".15" /><path d="M8 16 16 9l8 7v8h-5v-5h-6v5H8z" fill="#fff" /></svg>
            <div><b>Gestor de Reparaciones</b><small>Residencial</small></div>
          </div>
          <nav>
            <NavLink to="/" end>Panel</NavLink>
            <NavLink to="/solicitudes">Solicitudes</NavLink>
            <NavLink to="/residentes">Residentes</NavLink>
            <NavLink to="/tecnicos">Técnicos</NavLink>
          </nav>
          <small className="pie">Proyecto final · Anddy Ortega · 2024-0243</small>
        </aside>
        <main className="contenido">
          <Routes>
            <Route path="/" element={<Panel />} />
            <Route path="/solicitudes" element={<Solicitudes />} />
            <Route path="/solicitudes/:id" element={<SolicitudDetalle />} />
            <Route path="/residentes" element={<Residentes />} />
            <Route path="/tecnicos" element={<Tecnicos />} />
            <Route path="*" element={<Navigate to="/" />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  );
}
