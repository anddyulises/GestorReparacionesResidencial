import type { Resultado } from '../models/tipos';

export const API_URL: string = import.meta.env.VITE_API_URL ?? 'http://localhost:5080/api';

/** Error con la lista de mensajes de validación devuelta por la API. */
export class ErrorApi extends Error {
  readonly errores: string[];
  constructor(mensaje: string, errores: string[] = []) {
    super(mensaje);
    this.name = 'ErrorApi';
    this.errores = errores;
  }
}

/**
 * Clase abstracta base de los servicios del frontend.
 * Encapsula fetch, el manejo de errores y la ruta del recurso.
 */
export abstract class ClienteHttp {
  protected abstract readonly recurso: string;

  protected async peticion<T>(ruta: string, opciones: RequestInit = {}): Promise<T> {
    let respuesta: Response;
    try {
      respuesta = await fetch(`${API_URL}${ruta}`, {
        headers: { 'Content-Type': 'application/json' },
        ...opciones,
      });
    } catch {
      throw new ErrorApi('No se pudo conectar con la API. ¿Está en ejecución?');
    }

    const cuerpo = (await respuesta.json().catch(() => null)) as Resultado<T> | null;
    if (!respuesta.ok || !cuerpo?.exito) {
      throw new ErrorApi(cuerpo?.mensaje ?? `Error ${respuesta.status}`, cuerpo?.errores ?? []);
    }
    return cuerpo.datos as T;
  }

  protected get<T>(ruta = ''): Promise<T> {
    return this.peticion<T>(`/${this.recurso}${ruta}`);
  }

  protected enviar<T>(metodo: 'POST' | 'PUT' | 'DELETE', ruta = '', cuerpo?: unknown): Promise<T> {
    return this.peticion<T>(`/${this.recurso}${ruta}`, {
      method: metodo,
      body: cuerpo === undefined ? undefined : JSON.stringify(cuerpo),
    });
  }
}
