using GestorReparaciones.Domain.Entities;
using GestorReparaciones.Domain.Enums;

namespace GestorReparaciones.Domain.Repository;

public interface ITecnicoRepository : IRepositorioBase<Tecnico>
{
    // Sobrecarga: todos los disponibles o solo los que atienden una especialidad.
    Task<IReadOnlyList<Tecnico>> ObtenerDisponiblesAsync();
    Task<IReadOnlyList<Tecnico>> ObtenerDisponiblesAsync(Especialidad especialidad);
    Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null);
}
