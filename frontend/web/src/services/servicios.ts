import type {
  Cotizacion, Especialidad, EstadoSolicitud, NuevaSolicitud, Prioridad, Residente, ResidenteForm,
  Resumen, Solicitud, SolicitudDetalle, Tecnico, TecnicoForm,
} from '../models/tipos';
import { ClienteHttp } from './ClienteHttp';

/** Servicio CRUD genérico: hereda de ClienteHttp y lo especializan las clases concretas. */
abstract class ServicioCrud<T, TForm> extends ClienteHttp {
  listar(): Promise<T[]> { return this.get<T[]>(); }
  obtener(id: number): Promise<T> { return this.get<T>(`/${id}`); }
  crear(datos: TForm): Promise<T> { return this.enviar<T>('POST', '', datos); }
  actualizar(id: number, datos: TForm): Promise<T> { return this.enviar<T>('PUT', `/${id}`, datos); }
  desactivar(id: number): Promise<T> { return this.enviar<T>('DELETE', `/${id}`); }
}

class ResidenteApi extends ServicioCrud<Residente, ResidenteForm> {
  protected readonly recurso = 'residentes';
  buscar(texto: string): Promise<Residente[]> {
    return this.get<Residente[]>(`?buscar=${encodeURIComponent(texto)}`);
  }
}

class TecnicoApi extends ServicioCrud<Tecnico, TecnicoForm> {
  protected readonly recurso = 'tecnicos';
  disponibles(especialidad?: Especialidad): Promise<Tecnico[]> {
    return this.get<Tecnico[]>(`/disponibles${especialidad ? `?especialidad=${especialidad}` : ''}`);
  }
  cotizar(id: number, horas: number, materiales: number, prioridadId?: number): Promise<Cotizacion> {
    const p = new URLSearchParams({ horas: String(horas), materiales: String(materiales) });
    if (prioridadId) p.set('prioridadId', String(prioridadId));
    return this.get<Cotizacion>(`/${id}/cotizacion?${p}`);
  }
}

class SolicitudApi extends ClienteHttp {
  protected readonly recurso = 'solicitudes';
  listar(filtro: { estado?: EstadoSolicitud; prioridadId?: number } = {}): Promise<Solicitud[]> {
    const p = new URLSearchParams();
    if (filtro.estado) p.set('estado', filtro.estado);
    if (filtro.prioridadId) p.set('prioridadId', String(filtro.prioridadId));
    const q = p.toString();
    return this.get<Solicitud[]>(q ? `?${q}` : '');
  }
  obtener(id: number) { return this.get<SolicitudDetalle>(`/${id}`); }
  crear(datos: NuevaSolicitud) { return this.enviar<SolicitudDetalle>('POST', '', datos); }
  asignar(id: number, tecnicoId: number) { return this.enviar<SolicitudDetalle>('POST', `/${id}/asignar`, { tecnicoId }); }
  iniciar(id: number, diagnostico: string) { return this.enviar<SolicitudDetalle>('POST', `/${id}/iniciar`, { diagnostico }); }
  completar(id: number, horasTrabajadas: number, costoMateriales: number, observaciones?: string) {
    return this.enviar<SolicitudDetalle>('POST', `/${id}/completar`, { horasTrabajadas, costoMateriales, observaciones });
  }
  cancelar(id: number, motivo: string) { return this.enviar<SolicitudDetalle>('POST', `/${id}/cancelar`, { motivo }); }
  cambiarPrioridad(id: number, prioridadId: number) {
    return this.enviar<SolicitudDetalle>('PUT', `/${id}/prioridad`, { prioridadId });
  }
}

class CatalogoApi extends ClienteHttp {
  protected readonly recurso = '';
  prioridades() { return this.peticion<Prioridad[]>('/prioridades'); }
  resumen() { return this.peticion<Resumen>('/reportes/resumen'); }
}

export const residentesApi = new ResidenteApi();
export const tecnicosApi = new TecnicoApi();
export const solicitudesApi = new SolicitudApi();
export const catalogoApi = new CatalogoApi();
