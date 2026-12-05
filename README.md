# Gestor de Solicitudes de Reparación Residencial

Proyecto final de Programación Orientada a Objetos.
**Autor:** Anddy Ulises Ortega Contreras · **Matrícula:** 2024-0243

Sistema para que un residencial registre las averías que reportan sus **residentes**, las asigne a **técnicos** según su especialidad, controle su **estado** y **prioridad**, y calcule el **costo** de cada **reparación**.

![Panel](docs/capturas/panel.png)

## Requisitos del proyecto y dónde se cumplen

| Requisito | Implementación |
|---|---|
| Conexión a base de datos | SQL Server 2022 con Entity Framework Core (`GestorReparaciones.Infrastructure/Context`) |
| Separación de capas | `Domain` → `Application` → `Infrastructure` → `Api`, más el frontend aparte |
| Arquitectura distribuida | 3 servicios independientes en Docker: `web`, `api` y `db`, comunicados por HTTP/JSON y TDS |
| Frontend (tecnología de la lista) | **React + TypeScript** (Vite) en `frontend/web` |
| Clases normales | `Residente`, `Tecnico`, `Solicitud`, `Reparacion`, `Prioridad`, `HistorialEstado` |
| Constructores | Todos con constructor; sobrecargados en `Residente`, `Tecnico`, `Solicitud`, `Prioridad`, `EntidadBase`, `Persona` |
| Clases abstractas | `EntidadBase`, `Persona`, `ServicioBase<,>`, `ValidadorBase<>`, `RepositorioBase<>`, `EntidadBaseConfiguration<>`, `ApiControllerBase`; en TypeScript `ClienteHttp` y `ServicioCrud` |
| Métodos abstractos | `ObtenerResumen()`, `Validar()`, `ObtenerRol()`, `MapearADto()`, `DefinirReglas()`, `ConfigurarEntidad()` |
| Sobrecargas | `Tecnico.CalcularCosto` (3), `Solicitud.Completar` (2), `Reparacion.AgregarMaterial` (2), `Reparacion.Finalizar` (2), `Residente.CrearSolicitud` (2), `Persona.ActualizarContacto` (2), `ITecnicoRepository.ObtenerDisponiblesAsync` (2), `ValidadorBase.Longitud/Requerido` (2) |

Documento de requerimientos: [docs/Requerimientos.md](docs/Requerimientos.md) · Diagrama de clases: [docs/diagrama-clases.md](docs/diagrama-clases.md)

## Arquitectura

![Arquitectura](docs/arquitectura.png)

```
GestorReparaciones.sln
├── src/
│   ├── GestorReparaciones.Domain          # Entidades, reglas de negocio, enums, interfaces de repositorio
│   │   ├── Core/          EntidadBase (abstracta), Persona (abstracta)
│   │   ├── Entities/      Residente, Tecnico, Solicitud, Reparacion, Prioridad, HistorialEstado
│   │   ├── Enums/         Especialidad, EstadoSolicitud
│   │   ├── Exceptions/    DomainException
│   │   └── Repository/    IRepositorioBase<T> y contratos específicos
│   ├── GestorReparaciones.Application     # Casos de uso
│   │   ├── Contract/      Interfaces de servicios
│   │   ├── Core/          ServicioBase (abstracta), ResultadoOperacion
│   │   ├── Dtos/          Objetos de transferencia
│   │   ├── Service/       Implementación de los servicios
│   │   └── Validations/   ValidadorBase (abstracta) y validadores por DTO
│   ├── GestorReparaciones.Infrastructure  # Acceso a datos
│   │   ├── Context/       DbContext de EF Core
│   │   ├── Configurations/Mapeo de tablas (Fluent API) y catálogo de prioridades
│   │   ├── Core/          RepositorioBase (abstracta)
│   │   ├── Repositories/  Repositorios concretos
│   │   └── Seed/          Creación de la BD y datos de ejemplo
│   └── GestorReparaciones.Api             # Web API REST + Swagger
├── frontend/web                           # React + TypeScript
├── docs/                                  # Diagramas y capturas
└── docker-compose.yml                     # db + api + web
```

## Reglas de negocio principales

- Ciclo de vida: **Pendiente → Asignada → En proceso → Completada**. Se puede **cancelar** mientras no esté cerrada. Cada cambio queda en `HistorialEstados`.
- Un técnico solo recibe solicitudes de su especialidad (los técnicos **General** atienden todas) y debe estar disponible.
- La **prioridad** (tabla `Prioridades`) fija el tiempo máximo de respuesta y un recargo: Baja 120 h / 0 %, Media 72 h / 0 %, Alta 24 h / 15 %, Urgente 4 h / 30 %.
- Costo final = horas × tarifa del técnico + materiales + recargo por prioridad.

## Cómo ejecutarlo

### Opción A: todo con Docker (recomendada)

Necesitas [Docker Desktop](https://www.docker.com/products/docker-desktop/).

```bash
docker compose up --build
```

- Frontend: http://localhost:8080
- API + Swagger: http://localhost:5080/swagger
- SQL Server: `localhost,1433` (usuario `sa`, clave `Reparaciones#2026`)

La API crea la base de datos y carga datos de ejemplo la primera vez. SQL Server tarda unos 20–30 s en arrancar; la API reintenta sola.

> En Mac con chip Apple (M1/M2/M3) activa en Docker Desktop: *Settings → General → Use Rosetta for x86/amd64 emulation*.

### Opción B: en modo desarrollo

1. Levanta solo la base de datos: `docker compose up db`
2. API (requiere .NET 8 SDK):
   ```bash
   cd src/GestorReparaciones.Api
   dotnet run
   ```
   Queda en http://localhost:5080/swagger
3. Frontend (requiere Node 20+):
   ```bash
   cd frontend/web
   npm install
   npm run dev
   ```
   Abre http://localhost:5173

## Endpoints principales

| Método | Ruta | Descripción |
|---|---|---|
| GET/POST | `/api/residentes` | Listar (con `?buscar=`) / registrar |
| PUT/DELETE | `/api/residentes/{id}` | Editar / desactivar |
| GET/POST | `/api/tecnicos` | Listar / registrar |
| GET | `/api/tecnicos/disponibles?especialidad=` | Técnicos disponibles |
| GET | `/api/tecnicos/{id}/cotizacion?horas=&materiales=&prioridadId=` | Cotización (usa las 3 sobrecargas de `CalcularCosto`) |
| GET/POST | `/api/solicitudes` | Listar con filtros (`estado`, `prioridadId`, …) / crear |
| GET | `/api/solicitudes/{id}` | Detalle con reparación e historial |
| POST | `/api/solicitudes/{id}/asignar` · `/iniciar` · `/completar` · `/cancelar` | Cambios de estado |
| PUT | `/api/solicitudes/{id}/prioridad` | Cambiar prioridad |
| GET | `/api/prioridades` · `/api/reportes/resumen` | Catálogo y panel |

## Capturas

| Solicitudes | Detalle con costos e historial |
|---|---|
| ![](docs/capturas/solicitudes.png) | ![](docs/capturas/detalle.png) |
| **Técnicos – cotización** | **Nueva solicitud** |
| ![](docs/capturas/cotizacion.png) | ![](docs/capturas/nueva-solicitud.png) |
