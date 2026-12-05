using GestorReparaciones.Domain.Core;
using GestorReparaciones.Domain.Exceptions;

namespace GestorReparaciones.Domain.Entities;

/// <summary>
/// Catálogo de prioridades guardado en la base de datos.
/// Cada prioridad define un recargo sobre el costo y un tiempo máximo de respuesta.
/// </summary>
public class Prioridad : EntidadBase
{
    public string Nombre { get; private set; } = string.Empty;
    public int Nivel { get; private set; }
    public decimal RecargoPorcentaje { get; private set; }
    public int TiempoRespuestaHoras { get; private set; }

    protected Prioridad() { } // Requerido por EF Core

    public Prioridad(string nombre, int nivel, decimal recargoPorcentaje, int tiempoRespuestaHoras)
    {
        Nombre = nombre;
        Nivel = nivel;
        RecargoPorcentaje = recargoPorcentaje;
        TiempoRespuestaHoras = tiempoRespuestaHoras;
        Validar();
    }

    // Sobrecarga de constructor con Id explícito, usada para los datos semilla.
    public Prioridad(int id, string nombre, int nivel, decimal recargoPorcentaje, int tiempoRespuestaHoras)
        : this(nombre, nivel, recargoPorcentaje, tiempoRespuestaHoras)
    {
        Id = id;
    }

    public decimal CalcularRecargo(decimal monto) => Math.Round(monto * RecargoPorcentaje / 100m, 2);

    public DateTime CalcularFechaLimite(DateTime desde) => desde.AddHours(TiempoRespuestaHoras);

    public override void Validar()
    {
        if (string.IsNullOrWhiteSpace(Nombre)) throw new DomainException("La prioridad necesita un nombre.");
        if (Nivel < 1) throw new DomainException("El nivel de prioridad debe ser mayor que cero.");
        if (RecargoPorcentaje < 0) throw new DomainException("El recargo no puede ser negativo.");
        if (TiempoRespuestaHoras <= 0) throw new DomainException("El tiempo de respuesta debe ser positivo.");
    }

    public override string ObtenerResumen() =>
        $"{Nombre} (nivel {Nivel}, recargo {RecargoPorcentaje}%, respuesta en {TiempoRespuestaHoras} h)";
}
