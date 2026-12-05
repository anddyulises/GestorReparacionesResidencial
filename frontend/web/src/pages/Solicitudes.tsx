import { useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { catalogoApi, residentesApi, solicitudesApi } from '../services/servicios';
import { Alerta, Campo, EstadoBadge, Modal, PrioridadBadge, fecha, moneda, useDatos } from '../components/comunes';
import type { EstadoSolicitud, NuevaSolicitud } from '../models/tipos';
import { ESPECIALIDADES, ESTADOS, ETIQUETA_ESPECIALIDAD, ETIQUETA_ESTADO } from '../models/tipos';

const VACIA: NuevaSolicitud = { residenteId: 0, titulo: '', descripcion: '', categoria: 'General', prioridadId: 2 };

export default function Solicitudes() {
  const navegar = useNavigate();
  const [estado, setEstado] = useState<EstadoSolicitud | ''>('');
  const [prioridadId, setPrioridadId] = useState<number | ''>('');
  const lista = useDatos(() => solicitudesApi.listar({ estado: estado || undefined, prioridadId: prioridadId || undefined }), [estado, prioridadId]);
  const prioridades = useDatos(() => catalogoApi.prioridades());

  const [abierto, setAbierto] = useState(false);
  const [form, setForm] = useState<NuevaSolicitud>(VACIA);
  const [errorForm, setErrorForm] = useState<unknown>(null);
  const residentes = useDatos(() => (abierto ? residentesApi.listar() : Promise.resolve([])), [abierto]);

  const guardar = async (e: FormEvent) => {
    e.preventDefault();
    try {
      const creada = await solicitudesApi.crear(form);
      setAbierto(false);
      setForm(VACIA);
      navegar(`/solicitudes/${creada.solicitud.id}`);
    } catch (err) { setErrorForm(err); }
  };

  return (
    <>
      <div className="encabezado">
        <h1>Solicitudes de reparación</h1>
        <button className="btn" onClick={() => { setErrorForm(null); setAbierto(true); }}>+ Nueva solicitud</button>
      </div>

      <div className="filtros">
        <select value={estado} onChange={(e) => setEstado(e.target.value as EstadoSolicitud | '')}>
          <option value="">Todos los estados</option>
          {ESTADOS.map((s) => <option key={s} value={s}>{ETIQUETA_ESTADO[s]}</option>)}
        </select>
        <select value={prioridadId} onChange={(e) => setPrioridadId(e.target.value ? Number(e.target.value) : '')}>
          <option value="">Todas las prioridades</option>
          {prioridades.datos?.map((p) => <option key={p.id} value={p.id}>{p.nombre}</option>)}
        </select>
      </div>

      <Alerta error={lista.error} />
      <div className="tabla-contenedor">
        <table>
          <thead>
            <tr><th>#</th><th>Título</th><th>Residente</th><th>Categoría</th><th>Prioridad</th><th>Estado</th><th>Técnico</th><th>Límite</th><th>Costo</th></tr>
          </thead>
          <tbody>
            {lista.datos?.map((s) => (
              <tr key={s.id} className="clicable" onClick={() => navegar(`/solicitudes/${s.id}`)}>
                <td>{s.id}</td>
                <td>{s.titulo}</td>
                <td>{s.residente}<br /><small className="tenue">Unidad {s.unidad}</small></td>
                <td>{ETIQUETA_ESPECIALIDAD[s.categoria]}</td>
                <td><PrioridadBadge nombre={s.prioridad} nivel={s.nivelPrioridad} /></td>
                <td><EstadoBadge estado={s.estado} /></td>
                <td>{s.tecnico ?? <span className="tenue">Sin asignar</span>}</td>
                <td className={s.vencida ? 'texto-alerta' : ''}>{fecha(s.fechaLimite)}{s.vencida && ' ⚠'}</td>
                <td>{moneda(s.costoTotal)}</td>
              </tr>
            ))}
            {lista.datos?.length === 0 && <tr><td colSpan={9} className="tenue centro">No hay solicitudes.</td></tr>}
          </tbody>
        </table>
      </div>

      <Modal titulo="Nueva solicitud" abierto={abierto} onCerrar={() => setAbierto(false)}>
        <form onSubmit={guardar} className="formulario">
          <Alerta error={errorForm} />
          <Campo etiqueta="Residente">
            <select required value={form.residenteId || ''} onChange={(e) => setForm({ ...form, residenteId: Number(e.target.value) })}>
              <option value="">Seleccione…</option>
              {residentes.datos?.filter((r) => r.activo).map((r) => (
                <option key={r.id} value={r.id}>{r.nombreCompleto} — {r.unidad}</option>
              ))}
            </select>
          </Campo>
          <Campo etiqueta="Título">
            <input required minLength={5} maxLength={100} value={form.titulo} onChange={(e) => setForm({ ...form, titulo: e.target.value })} />
          </Campo>
          <Campo etiqueta="Descripción de la avería">
            <textarea required minLength={10} rows={3} value={form.descripcion} onChange={(e) => setForm({ ...form, descripcion: e.target.value })} />
          </Campo>
          <div className="fila-2">
            <Campo etiqueta="Categoría">
              <select value={form.categoria} onChange={(e) => setForm({ ...form, categoria: e.target.value as NuevaSolicitud['categoria'] })}>
                {ESPECIALIDADES.map((c) => <option key={c} value={c}>{ETIQUETA_ESPECIALIDAD[c]}</option>)}
              </select>
            </Campo>
            <Campo etiqueta="Prioridad">
              <select value={form.prioridadId} onChange={(e) => setForm({ ...form, prioridadId: Number(e.target.value) })}>
                {prioridades.datos?.map((p) => (
                  <option key={p.id} value={p.id}>{p.nombre} ({p.tiempoRespuestaHoras} h{p.recargoPorcentaje > 0 ? `, +${p.recargoPorcentaje}%` : ''})</option>
                ))}
              </select>
            </Campo>
          </div>
          <div className="acciones"><button className="btn">Registrar solicitud</button></div>
        </form>
      </Modal>
    </>
  );
}
