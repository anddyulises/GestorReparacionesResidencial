import { useState, type FormEvent } from 'react';
import { residentesApi } from '../services/servicios';
import { Alerta, Campo, Modal, useDatos } from '../components/comunes';
import type { Residente, ResidenteForm } from '../models/tipos';

const VACIO: ResidenteForm = { nombre: '', apellido: '', cedula: '', telefono: '', email: '', direccion: '', unidad: '', sector: '' };

export default function Residentes() {
  const [buscar, setBuscar] = useState('');
  const lista = useDatos(() => (buscar.trim() ? residentesApi.buscar(buscar) : residentesApi.listar()), [buscar]);
  const [editando, setEditando] = useState<Residente | null>(null);
  const [abierto, setAbierto] = useState(false);
  const [form, setForm] = useState<ResidenteForm>(VACIO);
  const [error, setError] = useState<unknown>(null);

  const abrir = (r?: Residente) => {
    setEditando(r ?? null);
    setForm(r ? { nombre: r.nombre, apellido: r.apellido, cedula: r.cedula, telefono: r.telefono, email: r.email ?? '',
                  direccion: r.direccion, unidad: r.unidad, sector: r.sector ?? '' } : VACIO);
    setError(null);
    setAbierto(true);
  };

  const guardar = async (e: FormEvent) => {
    e.preventDefault();
    try {
      if (editando) await residentesApi.actualizar(editando.id, form);
      else await residentesApi.crear(form);
      setAbierto(false);
      lista.recargar();
    } catch (err) { setError(err); }
  };

  const desactivar = async (r: Residente) => {
    if (!window.confirm(`¿Desactivar a ${r.nombreCompleto}?`)) return;
    try { await residentesApi.desactivar(r.id); lista.recargar(); } catch (err) { setError(err); }
  };

  const campo = (k: keyof ResidenteForm) => ({
    value: (form[k] ?? '') as string,
    onChange: (e: { target: { value: string } }) => setForm({ ...form, [k]: e.target.value }),
  });

  return (
    <>
      <div className="encabezado">
        <h1>Residentes</h1>
        <button className="btn" onClick={() => abrir()}>+ Nuevo residente</button>
      </div>
      <div className="filtros">
        <input placeholder="Buscar por nombre, cédula o unidad…" value={buscar} onChange={(e) => setBuscar(e.target.value)} />
      </div>
      <Alerta error={lista.error ?? (abierto ? null : error)} />
      <div className="tabla-contenedor">
        <table>
          <thead><tr><th>Nombre</th><th>Cédula</th><th>Teléfono</th><th>Unidad</th><th>Dirección</th><th>Solicitudes</th><th>Estado</th><th></th></tr></thead>
          <tbody>
            {lista.datos?.map((r) => (
              <tr key={r.id} className={r.activo ? '' : 'inactivo'}>
                <td>{r.nombreCompleto}<br /><small className="tenue">{r.email}</small></td>
                <td>{r.cedula}</td><td>{r.telefono}</td><td>{r.unidad}</td>
                <td>{r.direccion}{r.sector ? `, ${r.sector}` : ''}</td>
                <td className="centro">{r.totalSolicitudes}</td>
                <td>{r.activo ? 'Activo' : 'Inactivo'}</td>
                <td className="botones-fila">
                  <button className="btn-enlace" onClick={() => abrir(r)}>Editar</button>
                  {r.activo && <button className="btn-enlace peligro" onClick={() => desactivar(r)}>Desactivar</button>}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <Modal titulo={editando ? 'Editar residente' : 'Nuevo residente'} abierto={abierto} onCerrar={() => setAbierto(false)}>
        <form onSubmit={guardar} className="formulario">
          <Alerta error={error} />
          <div className="fila-2">
            <Campo etiqueta="Nombre"><input required {...campo('nombre')} /></Campo>
            <Campo etiqueta="Apellido"><input required {...campo('apellido')} /></Campo>
          </div>
          <div className="fila-2">
            <Campo etiqueta="Cédula"><input required placeholder="001-1234567-8" {...campo('cedula')} /></Campo>
            <Campo etiqueta="Teléfono"><input required placeholder="809-555-1234" {...campo('telefono')} /></Campo>
          </div>
          <Campo etiqueta="Correo (opcional)"><input type="email" {...campo('email')} /></Campo>
          <Campo etiqueta="Dirección"><input required {...campo('direccion')} /></Campo>
          <div className="fila-2">
            <Campo etiqueta="Unidad (apto/casa)"><input required {...campo('unidad')} /></Campo>
            <Campo etiqueta="Sector (opcional)"><input {...campo('sector')} /></Campo>
          </div>
          <div className="acciones"><button className="btn">Guardar</button></div>
        </form>
      </Modal>
    </>
  );
}
