import { useState, type FormEvent } from 'react';
import { catalogoApi, tecnicosApi } from '../services/servicios';
import { Alerta, Campo, Modal, moneda, useDatos } from '../components/comunes';
import type { Cotizacion, Tecnico, TecnicoForm } from '../models/tipos';
import { ESPECIALIDADES, ETIQUETA_ESPECIALIDAD } from '../models/tipos';

const VACIO: TecnicoForm = { nombre: '', apellido: '', cedula: '', telefono: '', email: '', especialidad: 'General', tarifaPorHora: null, disponible: true };

export default function Tecnicos() {
  const lista = useDatos(() => tecnicosApi.listar());
  const prioridades = useDatos(() => catalogoApi.prioridades());
  const [editando, setEditando] = useState<Tecnico | null>(null);
  const [abierto, setAbierto] = useState(false);
  const [form, setForm] = useState<TecnicoForm>(VACIO);
  const [error, setError] = useState<unknown>(null);

  const [cotizando, setCotizando] = useState<Tecnico | null>(null);
  const [horas, setHoras] = useState(2);
  const [materiales, setMateriales] = useState(0);
  const [prioridadId, setPrioridadId] = useState<number>(3);
  const [cotizacion, setCotizacion] = useState<Cotizacion | null>(null);

  const abrir = (t?: Tecnico) => {
    setEditando(t ?? null);
    setForm(t ? { nombre: t.nombre, apellido: t.apellido, cedula: t.cedula, telefono: t.telefono, email: t.email ?? '',
                  especialidad: t.especialidad, tarifaPorHora: t.tarifaPorHora, disponible: t.disponible } : VACIO);
    setError(null);
    setAbierto(true);
  };

  const guardar = async (e: FormEvent) => {
    e.preventDefault();
    try {
      if (editando) await tecnicosApi.actualizar(editando.id, form);
      else await tecnicosApi.crear(form);
      setAbierto(false);
      lista.recargar();
    } catch (err) { setError(err); }
  };

  const desactivar = async (t: Tecnico) => {
    if (!window.confirm(`¿Desactivar a ${t.nombreCompleto}?`)) return;
    try { await tecnicosApi.desactivar(t.id); lista.recargar(); } catch (err) { setError(err); }
  };

  const cotizar = async (e: FormEvent) => {
    e.preventDefault();
    if (!cotizando) return;
    try { setCotizacion(await tecnicosApi.cotizar(cotizando.id, horas, materiales, prioridadId)); setError(null); }
    catch (err) { setError(err); }
  };

  return (
    <>
      <div className="encabezado">
        <h1>Técnicos</h1>
        <button className="btn" onClick={() => abrir()}>+ Nuevo técnico</button>
      </div>
      <Alerta error={lista.error ?? (abierto || cotizando ? null : error)} />
      <div className="tabla-contenedor">
        <table>
          <thead><tr><th>Nombre</th><th>Especialidad</th><th>Tarifa/h</th><th>Teléfono</th><th>Trabajos activos</th><th>Disponibilidad</th><th></th></tr></thead>
          <tbody>
            {lista.datos?.map((t) => (
              <tr key={t.id} className={t.activo ? '' : 'inactivo'}>
                <td>{t.nombreCompleto}<br /><small className="tenue">{t.cedula}</small></td>
                <td>{ETIQUETA_ESPECIALIDAD[t.especialidad]}</td>
                <td>{moneda(t.tarifaPorHora)}</td>
                <td>{t.telefono}</td>
                <td className="centro">{t.trabajosActivos}</td>
                <td><span className={`badge ${t.disponible ? 'estado-Completada' : 'estado-Cancelada'}`}>{t.activo ? (t.disponible ? 'Disponible' : 'No disponible') : 'Inactivo'}</span></td>
                <td className="botones-fila">
                  <button className="btn-enlace" onClick={() => { setCotizando(t); setCotizacion(null); setError(null); }}>Cotizar</button>
                  <button className="btn-enlace" onClick={() => abrir(t)}>Editar</button>
                  {t.activo && <button className="btn-enlace peligro" onClick={() => desactivar(t)}>Desactivar</button>}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <Modal titulo={editando ? 'Editar técnico' : 'Nuevo técnico'} abierto={abierto} onCerrar={() => setAbierto(false)}>
        <form onSubmit={guardar} className="formulario">
          <Alerta error={error} />
          <div className="fila-2">
            <Campo etiqueta="Nombre"><input required value={form.nombre} onChange={(e) => setForm({ ...form, nombre: e.target.value })} /></Campo>
            <Campo etiqueta="Apellido"><input required value={form.apellido} onChange={(e) => setForm({ ...form, apellido: e.target.value })} /></Campo>
          </div>
          <div className="fila-2">
            <Campo etiqueta="Cédula"><input required placeholder="001-1234567-8" value={form.cedula} onChange={(e) => setForm({ ...form, cedula: e.target.value })} /></Campo>
            <Campo etiqueta="Teléfono"><input required placeholder="809-555-1234" value={form.telefono} onChange={(e) => setForm({ ...form, telefono: e.target.value })} /></Campo>
          </div>
          <Campo etiqueta="Correo (opcional)"><input type="email" value={form.email ?? ''} onChange={(e) => setForm({ ...form, email: e.target.value })} /></Campo>
          <div className="fila-2">
            <Campo etiqueta="Especialidad">
              <select value={form.especialidad} onChange={(e) => setForm({ ...form, especialidad: e.target.value as TecnicoForm['especialidad'] })}>
                {ESPECIALIDADES.map((c) => <option key={c} value={c}>{ETIQUETA_ESPECIALIDAD[c]}</option>)}
              </select>
            </Campo>
            <Campo etiqueta="Tarifa por hora (vacío = RD$500)">
              <input type="number" min={1} value={form.tarifaPorHora ?? ''} onChange={(e) => setForm({ ...form, tarifaPorHora: e.target.value ? Number(e.target.value) : null })} />
            </Campo>
          </div>
          {editando && (
            <label className="check"><input type="checkbox" checked={form.disponible} onChange={(e) => setForm({ ...form, disponible: e.target.checked })} /> Disponible para nuevos trabajos</label>
          )}
          <div className="acciones"><button className="btn">Guardar</button></div>
        </form>
      </Modal>

      <Modal titulo={`Cotizar con ${cotizando?.nombreCompleto ?? ''}`} abierto={!!cotizando} onCerrar={() => setCotizando(null)}>
        <form onSubmit={cotizar} className="formulario">
          <Alerta error={error} />
          <div className="fila-3">
            <Campo etiqueta="Horas"><input type="number" min={0.25} step={0.25} value={horas} onChange={(e) => setHoras(Number(e.target.value))} /></Campo>
            <Campo etiqueta="Materiales (RD$)"><input type="number" min={0} value={materiales} onChange={(e) => setMateriales(Number(e.target.value))} /></Campo>
            <Campo etiqueta="Prioridad">
              <select value={prioridadId} onChange={(e) => setPrioridadId(Number(e.target.value))}>
                {prioridades.datos?.map((p) => <option key={p.id} value={p.id}>{p.nombre} (+{p.recargoPorcentaje}%)</option>)}
              </select>
            </Campo>
          </div>
          <div className="acciones"><button className="btn">Calcular</button></div>
          {cotizacion && (
            <dl className="datos">
              <dt>Solo mano de obra</dt><dd>{moneda(cotizacion.soloManoObra)}</dd>
              <dt>Mano de obra + materiales</dt><dd>{moneda(cotizacion.manoObraYMateriales)}</dd>
              <dt className="total">Total con prioridad {cotizacion.prioridad}</dt><dd className="total">{moneda(cotizacion.totalConRecargo)}</dd>
            </dl>
          )}
        </form>
      </Modal>
    </>
  );
}
