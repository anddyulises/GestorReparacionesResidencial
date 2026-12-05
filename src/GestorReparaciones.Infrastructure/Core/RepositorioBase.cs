using GestorReparaciones.Domain.Core;
using GestorReparaciones.Domain.Repository;
using GestorReparaciones.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GestorReparaciones.Infrastructure.Core;

/// <summary>
/// Repositorio genérico abstracto con las operaciones CRUD comunes.
/// Las derivadas pueden sobrescribir Consulta() para incluir relaciones.
/// </summary>
public abstract class RepositorioBase<T> : IRepositorioBase<T> where T : EntidadBase
{
    protected readonly GestorReparacionesContext Contexto;
    protected readonly DbSet<T> Entidades;

    protected RepositorioBase(GestorReparacionesContext contexto)
    {
        Contexto = contexto;
        Entidades = contexto.Set<T>();
    }

    /// <summary>Consulta base; las clases hijas la amplían con Include().</summary>
    protected virtual IQueryable<T> Consulta() => Entidades;

    public virtual Task<T?> ObtenerPorIdAsync(int id) => Consulta().FirstOrDefaultAsync(e => e.Id == id);

    public virtual async Task<IReadOnlyList<T>> ObtenerTodosAsync() => await Consulta().ToListAsync();

    public Task<bool> ExisteAsync(int id) => Entidades.AnyAsync(e => e.Id == id);

    public async Task AgregarAsync(T entidad) => await Entidades.AddAsync(entidad);

    public void Actualizar(T entidad) => Entidades.Update(entidad);

    public void Eliminar(T entidad) => Entidades.Remove(entidad);

    public Task<int> GuardarCambiosAsync() => Contexto.SaveChangesAsync();
}
