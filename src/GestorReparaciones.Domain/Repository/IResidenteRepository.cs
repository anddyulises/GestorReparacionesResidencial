using GestorReparaciones.Domain.Entities;

namespace GestorReparaciones.Domain.Repository;

public interface IResidenteRepository : IRepositorioBase<Residente>
{
    Task<IReadOnlyList<Residente>> BuscarAsync(string texto);
    Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null);
}
