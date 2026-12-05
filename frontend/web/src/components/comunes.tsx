import { useEffect, useState, type ReactNode } from 'react';
import type { EstadoSolicitud } from '../models/tipos';
import { ETIQUETA_ESTADO } from '../models/tipos';
import { ErrorApi } from '../services/ClienteHttp';

export const moneda = (v?: number | null) =>
  v == null ? '—' : `RD$ ${v.toLocaleString('es-DO', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;

export const fecha = (v?: string | null) =>
  v ? new Date(v.endsWith('Z') ? v : `${v}Z`).toLocaleString('es-DO', { dateStyle: 'medium', timeStyle: 'short' }) : '—';

export function EstadoBadge({ estado }: { estado: EstadoSolicitud }) {
  return <span className={`badge estado-${estado}`}>{ETIQUETA_ESTADO[estado]}</span>;
}

export function PrioridadBadge({ nombre, nivel }: { nombre: string; nivel: number }) {
  return <span className={`badge prioridad-${nivel}`}>{nombre}</span>;
}

export function Modal({ titulo, abierto, onCerrar, children }: {
  titulo: string; abierto: boolean; onCerrar: () => void; children: ReactNode;
}) {
  if (!abierto) return null;
  return (
    <div className="modal-fondo" onClick={onCerrar}>
      <div className="modal" onClick={(e) => e.stopPropagation()} role="dialog" aria-label={titulo}>
        <div className="modal-cabecera">
          <h3>{titulo}</h3>
          <button className="btn-icono" onClick={onCerrar} aria-label="Cerrar">×</button>
        </div>
        {children}
      </div>
    </div>
  );
}

export function Alerta({ error }: { error: unknown }) {
  if (!error) return null;
  const msg = error instanceof Error ? error.message : String(error);
  const lista = error instanceof ErrorApi ? error.errores.filter((e) => e !== msg) : [];
  return (
    <div className="alerta">
      <strong>{msg}</strong>
      {lista.length > 0 && <ul>{lista.map((e) => <li key={e}>{e}</li>)}</ul>}
    </div>
  );
}

export function Campo({ etiqueta, children }: { etiqueta: string; children: ReactNode }) {
  return <label className="campo"><span>{etiqueta}</span>{children}</label>;
}

/** Hook para cargar datos asíncronos con estado de carga y error. */
export function useDatos<T>(cargar: () => Promise<T>, deps: unknown[] = []) {
  const [datos, setDatos] = useState<T | null>(null);
  const [error, setError] = useState<unknown>(null);
  const [cargando, setCargando] = useState(true);
  const [version, setVersion] = useState(0);

  useEffect(() => {
    let vigente = true;
    setCargando(true);
    cargar()
      .then((d) => { if (vigente) { setDatos(d); setError(null); } })
      .catch((e) => { if (vigente) setError(e); })
      .finally(() => { if (vigente) setCargando(false); });
    return () => { vigente = false; };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [...deps, version]);

  return { datos, error, cargando, recargar: () => setVersion((v) => v + 1) };
}
