using GestorReparaciones.Domain.Core;
using GestorReparaciones.Domain.Exceptions;

namespace GestorReparaciones.Application.Core;

/// <summary>
/// Clase abstracta base de los servicios. Cada servicio concreto define cómo
/// convertir su entidad en DTO (método abstracto) y reutiliza el manejo de errores.
/// </summary>
public abstract class ServicioBase<TEntidad, TDto> where TEntidad : EntidadBase
{
    protected abstract string NombreEntidad { get; }

    /// <summary>Método abstracto: conversión Entidad → DTO.</summary>
    protected abstract TDto MapearADto(TEntidad entidad);

    protected IReadOnlyList<TDto> MapearLista(IEnumerable<TEntidad> entidades) =>
        entidades.Select(MapearADto).ToList();

    /// <summary>Ejecuta una operación y traduce las excepciones de dominio a un resultado fallido.</summary>
    protected async Task<ResultadoOperacion<T>> EjecutarAsync<T>(Func<Task<ResultadoOperacion<T>>> operacion)
    {
        try
        {
            return await operacion();
        }
        catch (DomainException ex)
        {
            return ResultadoOperacion<T>.Fallo(ex.Message, TipoError.ReglaNegocio);
        }
    }

    protected ResultadoOperacion<T> NoEncontrado<T>(int id) => ResultadoOperacion<T>.NoEncontrado(NombreEntidad, id);
}
