# Diagrama de clases — Gestor de Solicitudes de Reparación Residencial

```mermaid
classDiagram
    direction TB

    class EntidadBase {
        <<abstract>>
        +int Id
        +DateTime FechaCreacion
        +DateTime? FechaModificacion
        +bool Activo
        #EntidadBase()
        #EntidadBase(int id)
        +ObtenerResumen()* string
        +Validar()* void
        +Desactivar() void
    }

    class Persona {
        <<abstract>>
        +string Nombre
        +string Apellido
        +string Cedula
        +string Telefono
        +string? Email
        +string NombreCompleto
        #Persona(nombre, apellido, cedula, telefono)
        #Persona(nombre, apellido, cedula, telefono, email)
        +ObtenerRol()* string
        +ActualizarContacto(telefono) void
        +ActualizarContacto(telefono, email) void
        +Validar() void
    }

    class Residente {
        +string Direccion
        +string Unidad
        +string? Sector
        +Residente(nombre, apellido, cedula, telefono, direccion, unidad)
        +Residente(nombre, apellido, cedula, telefono, email, direccion, unidad, sector)
        +CrearSolicitud(titulo, descripcion, prioridad) Solicitud
        +CrearSolicitud(titulo, descripcion, categoria, prioridad) Solicitud
        +ObtenerRol() string
    }

    class Tecnico {
        +Especialidad Especialidad
        +decimal TarifaPorHora
        +bool Disponible
        +Tecnico(nombre, apellido, cedula, telefono, especialidad)
        +Tecnico(nombre, apellido, cedula, telefono, email, especialidad, tarifa)
        +PuedeAtender(categoria) bool
        +CalcularCosto(horas) decimal
        +CalcularCosto(horas, materiales) decimal
        +CalcularCosto(horas, materiales, prioridad) decimal
        +ObtenerRol() string
    }

    class Solicitud {
        +string Titulo
        +string Descripcion
        +Especialidad Categoria
        +EstadoSolicitud Estado
        +DateTime FechaLimite
        +bool EstaVencida
        +Solicitud(residenteId, titulo, descripcion, prioridad)
        +Solicitud(residenteId, titulo, descripcion, categoria, prioridad)
        +AsignarTecnico(tecnico) void
        +IniciarTrabajo(diagnostico) void
        +Completar(horas, materiales) void
        +Completar(horas, materiales, observaciones) void
        +Cancelar(motivo) void
        +CambiarPrioridad(prioridad) void
    }

    class Reparacion {
        +string Diagnostico
        +decimal TarifaAplicada
        +decimal HorasTrabajadas
        +decimal CostoManoObra
        +decimal CostoMateriales
        +decimal Recargo
        +decimal CostoTotal
        +Reparacion(solicitudId, tecnicoId, diagnostico, tarifa)
        +AgregarMaterial(costo) void
        +AgregarMaterial(costoUnitario, cantidad) void
        +Finalizar(horas, recargo) void
        +Finalizar(horas, recargo, observaciones) void
    }

    class Prioridad {
        +string Nombre
        +int Nivel
        +decimal RecargoPorcentaje
        +int TiempoRespuestaHoras
        +CalcularRecargo(monto) decimal
        +CalcularFechaLimite(desde) DateTime
    }

    class HistorialEstado {
        +EstadoSolicitud? EstadoAnterior
        +EstadoSolicitud EstadoNuevo
        +string Comentario
    }

    EntidadBase <|-- Persona
    Persona <|-- Residente
    Persona <|-- Tecnico
    EntidadBase <|-- Solicitud
    EntidadBase <|-- Reparacion
    EntidadBase <|-- Prioridad
    EntidadBase <|-- HistorialEstado

    Residente "1" --> "0..*" Solicitud : crea
    Tecnico "0..1" --> "0..*" Solicitud : atiende
    Prioridad "1" --> "0..*" Solicitud : clasifica
    Solicitud "1" *-- "0..1" Reparacion : genera
    Solicitud "1" *-- "1..*" HistorialEstado : registra
    Tecnico "1" --> "0..*" Reparacion : realiza
```

**Enumeraciones:** `EstadoSolicitud` (Pendiente, Asignada, EnProceso, Completada, Cancelada) · `Especialidad` (General, Plomeria, Electricidad, Climatizacion, Carpinteria, Pintura, Albanileria, Cerrajeria).

`*` = método abstracto · `#` = protegido · Los métodos con el mismo nombre y distintos parámetros son **sobrecargas**.
