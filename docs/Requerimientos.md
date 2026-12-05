# Documento de Requerimientos — Gestor de Solicitudes de Reparación Residencial

Anddy Ulises Ortega Contreras · Matrícula 2024-0243 · Diciembre 2026

## Datos generales

| Campo | Valor |
| --- | --- |
| Estudiante | Anddy Ulises Ortega Contreras |
| Matrícula | 2024-0243 |
| Proyecto | Gestor de Solicitudes de Reparación Residencial |
| Asignatura | Programación Orientada a Objetos — Proyecto final |
| Repositorio | [github.com/anddyulises/GestorReparacionesResidencial](https://github.com/anddyulises/GestorReparacionesResidencial) |
| Tecnologías | C# / .NET 8, Entity Framework Core, SQL Server 2022, React + TypeScript, Docker |

Descripción asignada: registro de solicitudes, residentes y técnicos asignados. Clases Residente, Solicitud, Tecnico, Reparacion. Base de datos para prioridades, costos y estados.

## Idea del proyecto

El sistema centraliza las averías de un residencial: cada residente reporta un problema, la administración lo asigna a un técnico de la especialidad correcta y el sistema calcula el costo final según horas, materiales y prioridad.

### Problema del mundo real

En muchos residenciales de República Dominicana las averías se reportan por WhatsApp o en una libreta de la garita. Los reportes se pierden, nadie sabe qué técnico tiene cada trabajo, las urgencias (un breaker que se dispara, una fuga) esperan igual que un detalle de pintura y al final no hay registro de cuánto costó cada reparación.

### Objetivos

1. Registrar residentes y técnicos con sus datos de contacto y, en el caso del técnico, su especialidad y tarifa por hora.
2. Registrar cada solicitud con categoría y prioridad, y calcular su fecha límite de atención.
3. Asignar solo técnicos disponibles y aptos para la categoría de la avería.
4. Controlar el ciclo de vida de la solicitud y guardar el historial de cada cambio de estado.
5. Calcular y guardar el costo de cada reparación: mano de obra, materiales y recargo por prioridad.
6. Mostrar un panel con solicitudes abiertas, vencidas, completadas y costos.

### Alcance

Incluye la gestión de residentes, técnicos, solicitudes, reparaciones, prioridades e historial, una API REST y una aplicación web. No incluye inicio de sesión con usuarios y roles, facturación ni notificaciones por correo o SMS; quedan como mejoras futuras.

## Requerimientos

### Requerimientos funcionales

| Código | Requerimiento | Prioridad |
| --- | --- | --- |
| RF-01 | Registrar, editar, buscar y desactivar residentes (nombre, cédula, teléfono, correo, dirección, unidad, sector). | Alta |
| RF-02 | Registrar, editar y desactivar técnicos con especialidad, tarifa por hora y disponibilidad. | Alta |
| RF-03 | Registrar solicitudes con título, descripción, categoría y prioridad, asociadas a un residente. | Alta |
| RF-04 | Calcular la fecha límite de cada solicitud según el tiempo de respuesta de su prioridad. | Alta |
| RF-05 | Asignar o reasignar un técnico disponible cuya especialidad corresponda a la categoría. | Alta |
| RF-06 | Iniciar el trabajo con un diagnóstico, lo que crea la reparación. | Alta |
| RF-07 | Completar la reparación con horas trabajadas, materiales y observaciones, y calcular el costo total. | Alta |
| RF-08 | Cancelar una solicitud abierta indicando el motivo. | Media |
| RF-09 | Cambiar la prioridad de una solicitud abierta y recalcular su fecha límite. | Media |
| RF-10 | Guardar un historial con cada cambio de estado (fecha, estado anterior, estado nuevo, comentario). | Alta |
| RF-11 | Listar solicitudes filtrando por estado, prioridad, residente o técnico, marcando las vencidas. | Media |
| RF-12 | Cotizar un trabajo con un técnico: solo mano de obra, con materiales y con recargo por prioridad. | Media |
| RF-13 | Mostrar un panel con totales por estado, prioridad y categoría, solicitudes vencidas y costos. | Media |

### Requerimientos no funcionales

| Código | Requerimiento |
| --- | --- |
| RNF-01 | Persistencia en SQL Server mediante Entity Framework Core. |
| RNF-02 | Separación en capas: Dominio, Aplicación, Infraestructura y API, con dependencias hacia el dominio. |
| RNF-03 | Arquitectura distribuida: frontend, API y base de datos en procesos o contenedores separados, comunicados por red. |
| RNF-04 | Frontend en React + TypeScript, adaptable a pantallas pequeñas. |
| RNF-05 | Validación de cada campo en la capa de aplicación y de las reglas de negocio en el dominio. |
| RNF-06 | Respuestas de la API en un formato uniforme (éxito, mensaje, errores, datos) y documentación con Swagger. |
| RNF-07 | Despliegue reproducible con un solo comando (`docker compose up`). |

### Reglas de negocio

- El ciclo de vida es Pendiente → Asignada → En proceso → Completada; una solicitud abierta también puede pasar a Cancelada.
- Solo se asigna un técnico activo y disponible. Atiende su propia especialidad; el técnico General atiende cualquier categoría.
- No se puede completar una solicitud que no esté en proceso, ni modificar una solicitud cerrada.
- La cédula es única por residente y por técnico, con formato 000-0000000-0.
- El costo total es horas × tarifa del técnico + materiales + recargo de la prioridad sobre ese subtotal.

| Prioridad | Tiempo de respuesta | Recargo |
| --- | --- | --- |
| Baja | 120 h | 0 % |
| Media | 72 h | 0 % |
| Alta | 24 h | 15 % |
| Urgente | 4 h | 30 % |

## Diseño preliminar

El sistema se divide en tres servicios que corren por separado (frontend, API y base de datos) y la API se organiza en cuatro capas que dependen del dominio.

### Arquitectura distribuida

El navegador carga el frontend desde su propio contenedor; el frontend llama a la API por HTTP/JSON y la API habla con SQL Server, que vive en un tercer contenedor. Cada servicio se puede reiniciar o escalar sin tocar los demás.

![Arquitectura distribuida](arquitectura.png)

### Separación de capas

| Capa | Proyecto | Responsabilidad | Depende de |
| --- | --- | --- | --- |
| Dominio | GestorReparaciones.Domain | Entidades, reglas de negocio, enumeraciones e interfaces de repositorio | Ninguna |
| Aplicación | GestorReparaciones.Application | Servicios (casos de uso), DTOs y validación de campos | Dominio |
| Infraestructura | GestorReparaciones.Infrastructure | Contexto de EF Core, mapeo de tablas, repositorios, datos iniciales | Dominio |
| Presentación | GestorReparaciones.Api | Controladores REST, Swagger, CORS, manejo de errores | Aplicación e Infraestructura |
| Cliente | frontend/web | Interfaz React + TypeScript | API (por HTTP) |

### Diagrama de clases

EntidadBase es la raíz abstracta de todas las entidades; Persona, también abstracta, agrupa los datos comunes de Residente y Tecnico. Una Solicitud pertenece a un residente, tiene una prioridad, puede tener un técnico y genera como máximo una Reparacion y varios registros de HistorialEstado.

![Diagrama de clases](diagrama-clases.png)

Enumeraciones: EstadoSolicitud (Pendiente, Asignada, EnProceso, Completada, Cancelada) y Especialidad (General, Plomeria, Electricidad, Climatizacion, Carpinteria, Pintura, Albanileria, Cerrajeria). En el diagrama, `*` marca los métodos abstractos y `#` los miembros protegidos. Versión editable en [diagrama-clases.md](diagrama-clases.md).

### Modelo de datos

| Tabla | Campos principales | Relaciones |
| --- | --- | --- |
| Residentes | Id, Nombre, Apellido, Cedula (única), Telefono, Email, Direccion, Unidad, Sector, Activo | 1 a N con Solicitudes |
| Tecnicos | Id, Nombre, Apellido, Cedula (única), Telefono, Email, Especialidad, TarifaPorHora, Disponible | 1 a N con Solicitudes y Reparaciones |
| Prioridades | Id, Nombre, Nivel, RecargoPorcentaje, TiempoRespuestaHoras | 1 a N con Solicitudes |
| Solicitudes | Id, Titulo, Descripcion, Categoria, Estado, FechaLimite, FechaCierre, ResidenteId, TecnicoId, PrioridadId | 1 a 1 con Reparaciones, 1 a N con HistorialEstados |
| Reparaciones | Id, SolicitudId, TecnicoId, Diagnostico, TarifaAplicada, HorasTrabajadas, CostoManoObra, CostoMateriales, Recargo, CostoTotal | Pertenece a una solicitud y a un técnico |
| HistorialEstados | Id, SolicitudId, EstadoAnterior, EstadoNuevo, Comentario, FechaCreacion | Pertenece a una solicitud |

Todas las tablas incluyen además FechaCreacion, FechaModificacion y Activo, heredados de EntidadBase.

## Implementación y conceptos de POO

Cada concepto pedido aparece en el código del dominio y se repite en las demás capas; la tabla indica dónde encontrarlo.

| Concepto | Dónde se aplica | Ejemplo en el código |
| --- | --- | --- |
| Clases normales | Domain/Entities | `Residente`, `Tecnico`, `Solicitud`, `Reparacion`, `Prioridad`, `HistorialEstado`, con atributos privados de escritura y métodos de negocio |
| Constructores | Todas las entidades | `Residente(nombre, apellido, cedula, telefono, direccion, unidad)` valida los datos al crear el objeto; los constructores protegidos sin parámetros los usa EF Core |
| Constructores sobrecargados | Residente, Tecnico, Solicitud, Prioridad, Persona, EntidadBase | `Tecnico(..., especialidad)` usa la tarifa por defecto de RD$500 y llama con `this(...)` a `Tecnico(..., email, especialidad, tarifa)` |
| Clases abstractas | Domain, Application, Infrastructure, Api y frontend | `EntidadBase`, `Persona`, `ServicioBase<,>`, `ValidadorBase<>`, `RepositorioBase<>`, `EntidadBaseConfiguration<>`, `ApiControllerBase`; en TypeScript `ClienteHttp` y `ServicioCrud` |
| Métodos abstractos | Clases base | `ObtenerResumen()`, `Validar()`, `ObtenerRol()`, `MapearADto()`, `DefinirReglas()`, `ConfigurarEntidad()` |
| Sobrecarga de métodos | Entidades, validadores y repositorios | `Tecnico.CalcularCosto(horas)`, `(horas, materiales)` y `(horas, materiales, prioridad)`; `Solicitud.Completar` con o sin observaciones; `Reparacion.AgregarMaterial(costo)` y `(costoUnitario, cantidad)` |
| Herencia y polimorfismo | Persona → Residente / Tecnico | `ObtenerRol()` devuelve "Residente" o "Técnico"; `Tecnico.Desactivar()` sobrescribe el método virtual para marcarlo también como no disponible |
| Encapsulamiento | Todas las entidades | Las propiedades tienen `private set`; el estado solo cambia por métodos como `AsignarTecnico()` o `Completar()`, que validan las reglas |

### Ejemplo: cálculo de costo con sobrecarga

```csharp
public decimal CalcularCosto(decimal horas)
    => Math.Round(horas * TarifaPorHora, 2);

public decimal CalcularCosto(decimal horas, decimal materiales)
    => CalcularCosto(horas) + materiales;

public decimal CalcularCosto(decimal horas, decimal materiales, Prioridad prioridad)
{
    var subtotal = CalcularCosto(horas, materiales);
    return subtotal + prioridad.CalcularRecargo(subtotal);
}
```

Con un técnico de RD$650/h, 2 horas, RD$300 de materiales y prioridad Alta, las tres versiones devuelven RD$1,300, RD$1,600 y RD$1,840.

### Avance de la implementación

1. Implementación inicial: clases `EntidadBase`, `Persona` y las entidades con sus constructores y métodos sencillos, probadas con un programa de consola.
2. Persistencia: contexto de EF Core, configuraciones Fluent API, repositorios y catálogo de prioridades en la base de datos.
3. Aplicación y API: servicios, DTOs, validadores y controladores REST con Swagger.
4. Frontend: panel, solicitudes con su ciclo de vida, residentes, técnicos y cotizador.
5. Distribución: Dockerfiles y `docker-compose.yml` con los servicios db, api y web.

## Tecnologías, ejecución y entrega

| Componente | Tecnología |
| --- | --- |
| Lenguaje del backend | C# 12 / .NET 8 |
| API | ASP.NET Core Web API + Swagger |
| Acceso a datos | Entity Framework Core 8 (SQL Server) |
| Base de datos | SQL Server 2022 |
| Frontend | React 19 + TypeScript + Vite |
| Contenedores | Docker y Docker Compose (Nginx para el frontend) |

### Cómo ejecutarlo

1. Instalar Docker Desktop.
2. En la carpeta del repositorio, ejecutar `docker compose up --build`.
3. Abrir el frontend en http://localhost:8080 y la API en http://localhost:5080/swagger.

La API crea la base de datos y carga datos de ejemplo (4 residentes, 4 técnicos y 4 solicitudes en distintos estados) la primera vez que arranca.

### Entregables

- Documento de requerimientos: este documento.
- Código fuente: [github.com/anddyulises/GestorReparacionesResidencial](https://github.com/anddyulises/GestorReparacionesResidencial)
- Diagrama de clases: en este documento y en `docs/diagrama-clases.md`.
- Presentación del diseño y de los conceptos de POO.
