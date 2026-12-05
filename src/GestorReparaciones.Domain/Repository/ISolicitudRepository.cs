using GestorReparaciones.Domain.Entities;
using GestorReparaciones.Domain.Enums;

namespace GestorReparaciones.Domain.Repository;

public interface ISolicitudRepository : IRepositorioBase<Solicitud>
{
    /// <summary>Carga la solicitud con residente, técnico, prioridad, reparación e historial.</summary>
    Task<Solicitud?> ObtenerDetalleAsync(int id);
    Task<IReadOnlyList<Solicitud>> ObtenerFiltradasAsync(EstadoSolicitud? estado, int? prioridadId, int? residenteId, int? tecnicoId);
}
