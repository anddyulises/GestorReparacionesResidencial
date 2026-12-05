namespace GestorReparaciones.Application.Core;

public enum TipoError { Ninguno, Validacion, NoEncontrado, ReglaNegocio }

/// <summary>Respuesta uniforme de todos los servicios de la capa de aplicación.</summary>
public class ResultadoOperacion
{
    public bool Exito { get; protected init; }
    public string Mensaje { get; protected init; } = string.Empty;
    public IReadOnlyList<string> Errores { get; protected init; } = Array.Empty<string>();
    public TipoError TipoError { get; protected init; }

    public static ResultadoOperacion Ok(string mensaje) => new() { Exito = true, Mensaje = mensaje };

    // Sobrecargas de Fallo: con un mensaje, con lista de errores o con tipo de error.
    public static ResultadoOperacion Fallo(string mensaje) => Fallo(mensaje, TipoError.ReglaNegocio);

    public static ResultadoOperacion Fallo(string mensaje, TipoError tipo) =>
        new() { Exito = false, Mensaje = mensaje, Errores = new[] { mensaje }, TipoError = tipo };

    public static ResultadoOperacion Fallo(string mensaje, IEnumerable<string> errores) =>
        new() { Exito = false, Mensaje = mensaje, Errores = errores.ToList(), TipoError = TipoError.Validacion };
}

/// <summary>Versión genérica que además devuelve datos.</summary>
public class ResultadoOperacion<T> : ResultadoOperacion
{
    public T? Datos { get; private init; }

    public static ResultadoOperacion<T> Ok(T datos) => Ok(datos, "Operación realizada correctamente.");

    public static ResultadoOperacion<T> Ok(T datos, string mensaje) =>
        new() { Exito = true, Datos = datos, Mensaje = mensaje };

    public new static ResultadoOperacion<T> Fallo(string mensaje) => Fallo(mensaje, TipoError.ReglaNegocio);

    public new static ResultadoOperacion<T> Fallo(string mensaje, TipoError tipo) =>
        new() { Exito = false, Mensaje = mensaje, Errores = new[] { mensaje }, TipoError = tipo };

    public new static ResultadoOperacion<T> Fallo(string mensaje, IEnumerable<string> errores) =>
        new() { Exito = false, Mensaje = mensaje, Errores = errores.ToList(), TipoError = TipoError.Validacion };

    public static ResultadoOperacion<T> NoEncontrado(string entidad, int id) =>
        Fallo($"{entidad} con Id {id} no existe.", TipoError.NoEncontrado);
}
