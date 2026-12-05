// Modelos del frontend: reflejan los DTOs que expone la API.

export const ESPECIALIDADES = [
  'General', 'Plomeria', 'Electricidad', 'Climatizacion',
  'Carpinteria', 'Pintura', 'Albanileria', 'Cerrajeria',
] as const;
export type Especialidad = (typeof ESPECIALIDADES)[number];

export const ESTADOS = ['Pendiente', 'Asignada', 'EnProceso', 'Completada', 'Cancelada'] as const;
export type EstadoSolicitud = (typeof ESTADOS)[number];

export const ETIQUETA_ESTADO: Record<EstadoSolicitud, string> = {
  Pendiente: 'Pendiente', Asignada: 'Asignada', EnProceso: 'En proceso',
  Completada: 'Completada', Cancelada: 'Cancelada',
};

export const ETIQUETA_ESPECIALIDAD: Record<Especialidad, string> = {
  General: 'General', Plomeria: 'Plomería', Electricidad: 'Electricidad', Climatizacion: 'Climatización',
  Carpinteria: 'Carpintería', Pintura: 'Pintura', Albanileria: 'Albañilería', Cerrajeria: 'Cerrajería',
};

export interface Resultado<T> {
  exito: boolean;
  mensaje: string;
  errores: string[];
  datos?: T;
}

export interface Residente {
  id: number; nombre: string; apellido: string; nombreCompleto: string; cedula: string;
  telefono: string; email?: string | null; direccion: string; unidad: string; sector?: string | null;
  activo: boolean; totalSolicitudes: number;
}
export type ResidenteForm = Omit<Residente, 'id' | 'nombreCompleto' | 'activo' | 'totalSolicitudes'>;

export interface Tecnico {
  id: number; nombre: string; apellido: string; nombreCompleto: string; cedula: string;
  telefono: string; email?: string | null; especialidad: Especialidad; tarifaPorHora: number;
  disponible: boolean; activo: boolean; trabajosActivos: number;
}
export interface TecnicoForm {
  nombre: string; apellido: string; cedula: string; telefono: string; email?: string | null;
  especialidad: Especialidad; tarifaPorHora?: number | null; disponible: boolean;
}

export interface Prioridad {
  id: number; nombre: string; nivel: number; recargoPorcentaje: number; tiempoRespuestaHoras: number;
}

export interface Solicitud {
  id: number; titulo: string; categoria: Especialidad; estado: EstadoSolicitud;
  prioridadId: number; prioridad: string; nivelPrioridad: number;
  residenteId: number; residente: string; unidad: string;
  tecnicoId?: number | null; tecnico?: string | null;
  fechaCreacion: string; fechaLimite: string; vencida: boolean; costoTotal?: number | null;
}

export interface Reparacion {
  id: number; solicitudId: number; tecnicoId: number; tecnico: string; diagnostico: string;
  observaciones?: string | null; tarifaAplicada: number; horasTrabajadas: number;
  costoManoObra: number; costoMateriales: number; recargo: number; costoTotal: number;
  fechaInicio: string; fechaFin?: string | null;
}

export interface Historial {
  fecha: string; estadoAnterior?: EstadoSolicitud | null; estadoNuevo: EstadoSolicitud; comentario: string;
}

export interface SolicitudDetalle {
  solicitud: Solicitud; descripcion: string; fechaCierre?: string | null;
  reparacion?: Reparacion | null; historial: Historial[];
}

export interface NuevaSolicitud {
  residenteId: number; titulo: string; descripcion: string; categoria: Especialidad; prioridadId: number;
}

export interface Conteo { clave: string; cantidad: number; }

export interface Resumen {
  totalSolicitudes: number; abiertas: number; vencidas: number; completadas: number;
  costoTotalReparaciones: number; costoPromedio: number;
  porEstado: Conteo[]; porPrioridad: Conteo[]; porCategoria: Conteo[];
  tecnicosDisponibles: number; residentes: number;
}

export interface Cotizacion {
  tecnicoId: number; tecnico: string; horas: number; materiales: number;
  soloManoObra: number; manoObraYMateriales: number; prioridad?: string | null; totalConRecargo?: number | null;
}
