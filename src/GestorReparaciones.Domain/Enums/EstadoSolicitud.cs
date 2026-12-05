namespace GestorReparaciones.Domain.Enums;

/// <summary>Ciclo de vida de una solicitud de reparación.</summary>
public enum EstadoSolicitud
{
    Pendiente = 0,
    Asignada = 1,
    EnProceso = 2,
    Completada = 3,
    Cancelada = 4
}
