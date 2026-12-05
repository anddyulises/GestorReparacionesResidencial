using GestorReparaciones.Domain.Core;
using GestorReparaciones.Domain.Enums;
using GestorReparaciones.Domain.Exceptions;

namespace GestorReparaciones.Domain.Entities;

/// <summary>
/// Reporte de avería creado por un residente. Controla su ciclo de vida:
/// Pendiente → Asignada → EnProceso → Completada (o Cancelada).
/// </summary>
public class Solicitud : EntidadBase
{
    public string Titulo { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public Especialidad Categoria { get; private set; }
    public EstadoSolicitud Estado { get; private set; } = EstadoSolicitud.Pendiente;
    public DateTime FechaLimite { get; private set; }
    public DateTime? FechaCierre { get; private set; }

    public int ResidenteId { get; private set; }
    public Residente? Residente { get; private set; }

    public int PrioridadId { get; private set; }
    public Prioridad? Prioridad { get; private set; }

    public int? TecnicoId { get; private set; }
    public Tecnico? Tecnico { get; private set; }

    public Reparacion? Reparacion { get; private set; }
    public ICollection<HistorialEstado> Historial { get; private set; } = new List<HistorialEstado>();

    public bool EstaCerrada => Estado is EstadoSolicitud.Completada or EstadoSolicitud.Cancelada;
    public bool EstaVencida => !EstaCerrada && DateTime.UtcNow > FechaLimite;

    protected Solicitud() { } // Requerido por EF Core

    // Constructor para solicitudes generales.
    public Solicitud(int residenteId, string titulo, string descripcion, Prioridad prioridad)
        : this(residenteId, titulo, descripcion, Especialidad.General, prioridad) { }

    // Sobrecarga de constructor: con categoría específica.
    public Solicitud(int residenteId, string titulo, string descripcion, Especialidad categoria, Prioridad prioridad)
    {
        ResidenteId = residenteId;
        Titulo = titulo?.Trim() ?? string.Empty;
        Descripcion = descripcion?.Trim() ?? string.Empty;
        Categoria = categoria;
        AplicarPrioridad(prioridad);
        Historial.Add(new HistorialEstado(null, EstadoSolicitud.Pendiente, "Solicitud registrada"));
        Validar();
    }

    public void AsignarTecnico(Tecnico tecnico)
    {
        if (Estado is not (EstadoSolicitud.Pendiente or EstadoSolicitud.Asignada))
            throw new DomainException($"No se puede asignar un técnico a una solicitud en estado {Estado}.");
        if (!tecnico.Activo || !tecnico.Disponible)
            throw new DomainException($"{tecnico.NombreCompleto} no está disponible.");
        if (!tecnico.PuedeAtender(Categoria))
            throw new DomainException($"{tecnico.NombreCompleto} ({tecnico.Especialidad}) no atiende la categoría {Categoria}.");

        var comentario = TecnicoId is null ? $"Asignada a {tecnico.NombreCompleto}" : $"Reasignada a {tecnico.NombreCompleto}";
        TecnicoId = tecnico.Id;
        Tecnico = tecnico;
        CambiarEstado(EstadoSolicitud.Asignada, comentario);
    }

    public void IniciarTrabajo(string diagnostico)
    {
        if (Estado != EstadoSolicitud.Asignada)
            throw new DomainException("Solo se puede iniciar una solicitud que tenga técnico asignado.");
        if (Tecnico is null)
            throw new DomainException("Se debe cargar el técnico asignado para iniciar el trabajo.");

        Reparacion = new Reparacion(Id, Tecnico.Id, diagnostico, Tecnico.TarifaPorHora);
        CambiarEstado(EstadoSolicitud.EnProceso, "Trabajo iniciado");
    }

    // Sobrecarga: completar sin observaciones...
    public void Completar(decimal horasTrabajadas, decimal costoMateriales)
        => Completar(horasTrabajadas, costoMateriales, null);

    // ...o con observaciones del técnico.
    public void Completar(decimal horasTrabajadas, decimal costoMateriales, string? observaciones)
    {
        if (Estado != EstadoSolicitud.EnProceso || Reparacion is null)
            throw new DomainException("Solo se puede completar una solicitud en proceso.");
        if (Prioridad is null)
            throw new DomainException("Se debe cargar la prioridad para calcular el costo final.");

        if (costoMateriales > 0) Reparacion.AgregarMaterial(costoMateriales);
        Reparacion.Finalizar(horasTrabajadas, Prioridad.RecargoPorcentaje, observaciones);
        FechaCierre = DateTime.UtcNow;
        CambiarEstado(EstadoSolicitud.Completada, $"Reparación completada. Total RD${Reparacion.CostoTotal:N2}");
    }

    public void Cancelar(string motivo)
    {
        if (EstaCerrada) throw new DomainException("La solicitud ya está cerrada.");
        if (string.IsNullOrWhiteSpace(motivo)) throw new DomainException("Indique el motivo de la cancelación.");
        FechaCierre = DateTime.UtcNow;
        CambiarEstado(EstadoSolicitud.Cancelada, $"Cancelada: {motivo.Trim()}");
    }

    public void CambiarPrioridad(Prioridad nueva)
    {
        if (EstaCerrada) throw new DomainException("No se puede cambiar la prioridad de una solicitud cerrada.");
        AplicarPrioridad(nueva);
        MarcarModificado();
    }

    private void AplicarPrioridad(Prioridad prioridad)
    {
        PrioridadId = prioridad.Id;
        Prioridad = prioridad;
        FechaLimite = prioridad.CalcularFechaLimite(FechaCreacion);
    }

    private void CambiarEstado(EstadoSolicitud nuevo, string comentario)
    {
        Historial.Add(new HistorialEstado(Estado, nuevo, comentario));
        Estado = nuevo;
        MarcarModificado();
    }

    public override void Validar()
    {
        if (ResidenteId <= 0) throw new DomainException("La solicitud debe pertenecer a un residente.");
        if (Titulo.Length is < 5 or > 100) throw new DomainException("El título debe tener entre 5 y 100 caracteres.");
        if (Descripcion.Length < 10) throw new DomainException("Describa la avería con al menos 10 caracteres.");
    }

    public override string ObtenerResumen() =>
        $"Solicitud #{Id} '{Titulo}' — {Categoria}, {Prioridad?.Nombre ?? "sin prioridad"}, {Estado}";
}
