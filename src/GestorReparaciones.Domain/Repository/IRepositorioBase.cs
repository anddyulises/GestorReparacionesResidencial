using GestorReparaciones.Domain.Core;

namespace GestorReparaciones.Domain.Repository;

/// <summary>Contrato genérico de acceso a datos para cualquier entidad.</summary>
public interface IRepositorioBase<T> where T : EntidadBase
{
    Task<T?> ObtenerPorIdAsync(int id);
    Task<IReadOnlyList<T>> ObtenerTodosAsync();
    Task<bool> ExisteAsync(int id);
    Task AgregarAsync(T entidad);
    void Actualizar(T entidad);
    void Eliminar(T entidad);
    Task<int> GuardarCambiosAsync();
}
