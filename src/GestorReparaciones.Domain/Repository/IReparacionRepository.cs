using GestorReparaciones.Domain.Entities;

namespace GestorReparaciones.Domain.Repository;

public interface IReparacionRepository : IRepositorioBase<Reparacion>
{
    Task<IReadOnlyList<Reparacion>> ObtenerFinalizadasAsync(DateTime? desde = null, DateTime? hasta = null);
}
