import { useState, type FormEvent } from 'react';
import { Link, useParams } from 'react-router-dom';
import { catalogoApi, solicitudesApi, tecnicosApi } from '../services/servicios';
import { Alerta, Campo, EstadoBadge, Modal, PrioridadBadge, fecha, moneda, useDatos } from '../components/comunes';
import type { SolicitudDetalle as Detalle } from '../models/tipos';
import { ETIQUETA_ESPECIALIDAD, ETIQUETA_ESTADO } from '../models/tipos';

type Accion = 'asignar' | 'iniciar' | 'completar' | 'cancelar' | 'prioridad' | null;

export default function SolicitudDetalle() {
  const id = Number(useParams().id);
  const { datos, error, cargando, recargar } = useDatos(() => solicitudesApi.obtener(id), [id]);
  const [accion, setAccion] = useState<Accion>(null);

  if (cargando && !datos) return <p className="tenue">Cargando…</p>;
  if (error || !datos) return <Alerta error={error} />;

  const s = datos.solicitud;
  const abierta = s.estado !== 'Completada' && s.estado !== 'Cancelada';
  const r = datos.reparacion;

  return (
    <>
      <Link to="/solicitudes" className="volver">← Volver a solicitudes</Link>
      <div className="encabezado">
        <h1>#{s.id} · {s.titulo}</h1>
        <div className="botones">
          {(s.estado === 'Pendiente' || s.estado === 'Asignada') && (
            <button className="btn" onClick={() => setAccion('asignar')}>{s.tecnicoId ? 'Reasignar técnico' : 'Asignar técnico'}</button>
          )}
          {s.estado === 'Asignada' && <button className="btn" onClick={() => setAccion('iniciar')}>Iniciar trabajo</button>}
          {s.estado === 'EnProceso' && <button className="btn btn-exito" onClick={() => setAccion('completar')}>Completar</button>}
          {abierta && <button className="btn btn-secundario" onClick={() => setAccion('prioridad')}>Cambiar prioridad</button>}
          {abierta && <button className="btn btn-peligro" onClick={() => setAccion('cancelar')}>Cancelar</button>}
        </div>
      </div>

      <div className="rejilla-2">
        <div className="tarjeta">
          <h3>Datos de la solicitud</h3>
          <dl className="datos">
            <dt>Estado</dt><dd><EstadoBadge estado={s.estado} /></dd>
            <dt>Prioridad</dt><dd><PrioridadBadge nombre={s.prioridad} nivel={s.nivelPrioridad} /></dd>
            <dt>Categoría</dt><dd>{ETIQUETA_ESPECIALIDAD[s.categoria]}</dd>
            <dt>Residente</dt><dd>{s.residente} (unidad {s.unidad})</dd>
            <dt>Técnico</dt><dd>{s.tecnico ?? 'Sin asignar'}</dd>
            <dt>Registrada</dt><dd>{fecha(s.fechaCreacion)}</dd>
            <dt>Fecha límite</dt><dd className={s.vencida ? 'texto-alerta' : ''}>{fecha(s.fechaLimite)}{s.vencida && ' (vencida)'}</dd>
            {datos.fechaCierre && (<><dt>Cerrada</dt><dd>{fecha(datos.fechaCierre)}</dd></>)}
          </dl>
          <p className="descripcion">{datos.descripcion}</p>
        </div>

        <div className="tarjeta">
          <h3>Reparación y costos</h3>
          {!r && <p className="tenue">Aún no se ha iniciado el trabajo.</p>}
          {r && (
            <dl className="datos">
              <dt>Técnico</dt><dd>{r.tecnico}</dd>
              <dt>Diagnóstico</dt><dd>{r.diagnostico}</dd>
              <dt>Inicio</dt><dd>{fecha(r.fechaInicio)}</dd>
              {r.fechaFin && (<>
                <dt>Fin</dt><dd>{fecha(r.fechaFin)}</dd>
                <dt>Horas</dt><dd>{r.horasTrabajadas} h × {moneda(r.tarifaAplicada)}</dd>
                <dt>Mano de obra</dt><dd>{moneda(r.costoManoObra)}</dd>
                <dt>Materiales</dt><dd>{moneda(r.costoMateriales)}</dd>
                <dt>Recargo prioridad</dt><dd>{moneda(r.recargo)}</dd>
                <dt className="total">Total</dt><dd className="total">{moneda(r.costoTotal)}</dd>
                {r.observaciones && (<><dt>Observaciones</dt><dd>{r.observaciones}</dd></>)}
              </>)}
            </dl>
          )}
        </div>
      </div>

      <div className="tarjeta">
        <h3>Historial de estados</h3>
        <ol className="linea-tiempo">
          {datos.historial.map((h, i) => (
            <li key={i}>
              <span className="tenue">{fecha(h.fecha)}</span>
              <b>{h.estadoAnterior ? `${ETIQUETA_ESTADO[h.estadoAnterior]} → ` : ''}{ETIQUETA_ESTADO[h.estadoNuevo]}</b>
              <span>{h.comentario}</span>
            </li>
          ))}
        </ol>
      </div>

      {accion && (
        <DialogoAccion accion={accion} detalle={datos} onCerrar={() => setAccion(null)} onHecho={() => { setAccion(null); recargar(); }} />
      )}
    </>
  );
}

const TITULOS: Record<Exclude<Accion, null>, string> = {
  asignar: 'Asignar técnico', iniciar: 'Iniciar trabajo', completar: 'Completar reparación',
  cancelar: 'Cancelar solicitud', prioridad: 'Cambiar prioridad',
};

function DialogoAccion({ accion, detalle, onCerrar, onHecho }: {
  accion: Exclude<Accion, null>; detalle: Detalle; onCerrar: () => void; onHecho: () => void;
}) {
  const s = detalle.solicitud;
  const [error, setError] = useState<unknown>(null);
  const [texto, setTexto] = useState('');
  const [numero, setNumero] = useState<number>(accion === 'prioridad' ? s.prioridadId : 0);
  const [horas, setHoras] = useState(1);
  const [materiales, setMateriales] = useState(0);

  const tecnicos = useDatos(() => (accion === 'asignar' ? tecnicosApi.disponibles(s.categoria) : Promise.resolve([])), [accion]);
  const prioridades = useDatos(() => (accion === 'prioridad' ? catalogoApi.prioridades() : Promise.resolve([])), [accion]);

  const enviar = async (e: FormEvent) => {
    e.preventDefault();
    try {
      if (accion === 'asignar') await solicitudesApi.asignar(s.id, numero);
      if (accion === 'iniciar') await solicitudesApi.iniciar(s.id, texto);
      if (accion === 'completar') await solicitudesApi.completar(s.id, horas, materiales, texto || undefined);
      if (accion === 'cancelar') await solicitudesApi.cancelar(s.id, texto);
      if (accion === 'prioridad') await solicitudesApi.cambiarPrioridad(s.id, numero);
      onHecho();
    } catch (err) { setError(err); }
  };

  return (
    <Modal titulo={TITULOS[accion]} abierto onCerrar={onCerrar}>
      <form onSubmit={enviar} className="formulario">
        <Alerta error={error} />
        {accion === 'asignar' && (
          <Campo etiqueta={`Técnicos disponibles para ${ETIQUETA_ESPECIALIDAD[s.categoria]}`}>
            <select required value={numero || ''} onChange={(e) => setNumero(Number(e.target.value))}>
              <option value="">Seleccione…</option>
              {tecnicos.datos?.map((t) => (
                <option key={t.id} value={t.id}>{t.nombreCompleto} — {ETIQUETA_ESPECIALIDAD[t.especialidad]} ({moneda(t.tarifaPorHora)}/h)</option>
              ))}
            </select>
          </Campo>
        )}
        {accion === 'iniciar' && (
          <Campo etiqueta="Diagnóstico inicial">
            <textarea required minLength={5} rows={3} value={texto} onChange={(e) => setTexto(e.target.value)} />
          </Campo>
        )}
        {accion === 'completar' && (<>
          <div className="fila-2">
            <Campo etiqueta="Horas trabajadas">
              <input type="number" min={0.25} step={0.25} required value={horas} onChange={(e) => setHoras(Number(e.target.value))} />
            </Campo>
            <Campo etiqueta="Costo de materiales (RD$)">
              <input type="number" min={0} step={1} value={materiales} onChange={(e) => setMateriales(Number(e.target.value))} />
            </Campo>
          </div>
          <Campo etiqueta="Observaciones (opcional)">
            <textarea rows={2} value={texto} onChange={(e) => setTexto(e.target.value)} />
          </Campo>
        </>)}
        {accion === 'cancelar' && (
          <Campo etiqueta="Motivo de la cancelación">
            <textarea required rows={2} value={texto} onChange={(e) => setTexto(e.target.value)} />
          </Campo>
        )}
        {accion === 'prioridad' && (
          <Campo etiqueta="Nueva prioridad">
            <select value={numero} onChange={(e) => setNumero(Number(e.target.value))}>
              {prioridades.datos?.map((p) => <option key={p.id} value={p.id}>{p.nombre} ({p.tiempoRespuestaHoras} h)</option>)}
            </select>
          </Campo>
        )}
        <div className="acciones"><button className="btn">Confirmar</button></div>
      </form>
    </Modal>
  );
}
