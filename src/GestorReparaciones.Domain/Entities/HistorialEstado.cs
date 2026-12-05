using GestorReparaciones.Domain.Core;
using GestorReparaciones.Domain.Enums;

namespace GestorReparaciones.Domain.Entities;

/// <summary>Registro de cada cambio de estado de una solicitud (trazabilidad).</summary>
public class HistorialEstado : EntidadBase
{
    public int SolicitudId { get; private set; }
    public EstadoSolicitud? EstadoAnterior { get; private set; }
    public EstadoSolicitud EstadoNuevo { get; private set; }
    public string Comentario { get; private set; } = string.Empty;

    protected HistorialEstado() { } // Requerido por EF Core

    public HistorialEstado(EstadoSolicitud? anterior, EstadoSolicitud nuevo, string comentario)
    {
        EstadoAnterior = anterior;
        EstadoNuevo = nuevo;
        Comentario = comentario;
    }

    public override void Validar() { }

    public override string ObtenerResumen() =>
        $"{FechaCreacion:g}: {(EstadoAnterior?.ToString() ?? "—")} → {EstadoNuevo} ({Comentario})";
}
