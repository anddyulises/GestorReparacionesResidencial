import { catalogoApi } from '../services/servicios';
import { Alerta, moneda, useDatos } from '../components/comunes';
import type { Conteo } from '../models/tipos';
import { ETIQUETA_ESTADO, ETIQUETA_ESPECIALIDAD } from '../models/tipos';

function Barras({ titulo, datos, etiqueta }: { titulo: string; datos: Conteo[]; etiqueta?: (k: string) => string }) {
  const max = Math.max(1, ...datos.map((d) => d.cantidad));
  return (
    <div className="tarjeta">
      <h3>{titulo}</h3>
      {datos.length === 0 && <p className="tenue">Sin datos</p>}
      {datos.map((d) => (
        <div className="barra-fila" key={d.clave}>
          <span>{etiqueta ? etiqueta(d.clave) : d.clave}</span>
          <div className="barra"><div style={{ width: `${(d.cantidad / max) * 100}%` }} /></div>
          <b>{d.cantidad}</b>
        </div>
      ))}
    </div>
  );
}

export default function Panel() {
  const { datos: r, error, cargando } = useDatos(() => catalogoApi.resumen());
  if (cargando) return <p className="tenue">Cargando…</p>;
  if (error || !r) return <Alerta error={error} />;

  return (
    <>
      <h1>Panel general</h1>
      <div className="kpis">
        <div className="kpi"><span>Solicitudes</span><b>{r.totalSolicitudes}</b></div>
        <div className="kpi"><span>Abiertas</span><b>{r.abiertas}</b></div>
        <div className={`kpi ${r.vencidas > 0 ? 'kpi-alerta' : ''}`}><span>Vencidas</span><b>{r.vencidas}</b></div>
        <div className="kpi"><span>Completadas</span><b>{r.completadas}</b></div>
        <div className="kpi"><span>Costo total</span><b>{moneda(r.costoTotalReparaciones)}</b></div>
        <div className="kpi"><span>Costo promedio</span><b>{moneda(r.costoPromedio)}</b></div>
        <div className="kpi"><span>Técnicos disponibles</span><b>{r.tecnicosDisponibles}</b></div>
        <div className="kpi"><span>Residentes</span><b>{r.residentes}</b></div>
      </div>
      <div className="rejilla-3">
        <Barras titulo="Por estado" datos={r.porEstado}
                etiqueta={(k) => ETIQUETA_ESTADO[k as keyof typeof ETIQUETA_ESTADO] ?? k} />
        <Barras titulo="Por prioridad" datos={r.porPrioridad} />
        <Barras titulo="Por categoría" datos={r.porCategoria}
                etiqueta={(k) => ETIQUETA_ESPECIALIDAD[k as keyof typeof ETIQUETA_ESPECIALIDAD] ?? k} />
      </div>
    </>
  );
}
