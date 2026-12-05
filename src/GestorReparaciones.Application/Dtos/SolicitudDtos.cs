using GestorReparaciones.Domain.Enums;

namespace GestorReparaciones.Application.Dtos;

public record SolicitudDto(
    int Id, string Titulo, Especialidad Categoria, EstadoSolicitud Estado,
    int PrioridadId, string Prioridad, int NivelPrioridad,
    int ResidenteId, string Residente, string Unidad,
    int? TecnicoId, string? Tecnico,
    DateTime FechaCreacion, DateTime FechaLimite, bool Vencida, decimal? CostoTotal);

public record HistorialDto(DateTime Fecha, EstadoSolicitud? EstadoAnterior, EstadoSolicitud EstadoNuevo, string Comentario);

public record ReparacionDto(
    int Id, int SolicitudId, int TecnicoId, string Tecnico, string Diagnostico, string? Observaciones,
    decimal TarifaAplicada, decimal HorasTrabajadas, decimal CostoManoObra, decimal CostoMateriales,
    decimal Recargo, decimal CostoTotal, DateTime FechaInicio, DateTime? FechaFin);

public record SolicitudDetalleDto(
    SolicitudDto Solicitud, string Descripcion, DateTime? FechaCierre,
    ReparacionDto? Reparacion, IReadOnlyList<HistorialDto> Historial);

public class CrearSolicitudDto
{
    public int ResidenteId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public Especialidad Categoria { get; set; } = Especialidad.General;
    public int PrioridadId { get; set; }
}

public class AsignarTecnicoDto { public int TecnicoId { get; set; } }
public class IniciarTrabajoDto { public string Diagnostico { get; set; } = string.Empty; }
public class CambiarPrioridadDto { public int PrioridadId { get; set; } }
public class CancelarSolicitudDto { public string Motivo { get; set; } = string.Empty; }

public class CompletarSolicitudDto
{
    public decimal HorasTrabajadas { get; set; }
    public decimal CostoMateriales { get; set; }
    public string? Observaciones { get; set; }
}

public class FiltroSolicitudesDto
{
    public EstadoSolicitud? Estado { get; set; }
    public int? PrioridadId { get; set; }
    public int? ResidenteId { get; set; }
    public int? TecnicoId { get; set; }
}
