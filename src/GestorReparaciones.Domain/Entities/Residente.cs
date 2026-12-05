using GestorReparaciones.Domain.Core;
using GestorReparaciones.Domain.Enums;
using GestorReparaciones.Domain.Exceptions;

namespace GestorReparaciones.Domain.Entities;

/// <summary>Persona que vive en el residencial y reporta averías.</summary>
public class Residente : Persona
{
    public string Direccion { get; private set; } = string.Empty;
    public string Unidad { get; private set; } = string.Empty; // Apartamento o casa
    public string? Sector { get; private set; }

    public ICollection<Solicitud> Solicitudes { get; private set; } = new List<Solicitud>();

    protected Residente() { } // Requerido por EF Core

    public Residente(string nombre, string apellido, string cedula, string telefono, string direccion, string unidad)
        : base(nombre, apellido, cedula, telefono)
    {
        Direccion = direccion?.Trim() ?? string.Empty;
        Unidad = unidad?.Trim() ?? string.Empty;
        Validar();
    }

    // Sobrecarga de constructor: con correo y sector.
    public Residente(string nombre, string apellido, string cedula, string telefono, string? email,
                     string direccion, string unidad, string? sector)
        : base(nombre, apellido, cedula, telefono, email)
    {
        Direccion = direccion?.Trim() ?? string.Empty;
        Unidad = unidad?.Trim() ?? string.Empty;
        Sector = string.IsNullOrWhiteSpace(sector) ? null : sector.Trim();
        Validar();
    }

    public void ActualizarDomicilio(string direccion, string unidad, string? sector)
    {
        Direccion = direccion.Trim();
        Unidad = unidad.Trim();
        Sector = string.IsNullOrWhiteSpace(sector) ? null : sector.Trim();
        MarcarModificado();
        Validar();
    }

    // Sobrecarga: solicitud general (sin categoría específica)...
    public Solicitud CrearSolicitud(string titulo, string descripcion, Prioridad prioridad)
        => CrearSolicitud(titulo, descripcion, Especialidad.General, prioridad);

    // ...o con categoría.
    public Solicitud CrearSolicitud(string titulo, string descripcion, Especialidad categoria, Prioridad prioridad)
    {
        if (!Activo) throw new DomainException("Un residente inactivo no puede crear solicitudes.");
        var solicitud = new Solicitud(Id, titulo, descripcion, categoria, prioridad);
        Solicitudes.Add(solicitud);
        return solicitud;
    }

    public override string ObtenerRol() => "Residente";

    public override void Validar()
    {
        base.Validar();
        if (string.IsNullOrWhiteSpace(Direccion)) throw new DomainException("La dirección es obligatoria.");
        if (string.IsNullOrWhiteSpace(Unidad)) throw new DomainException("La unidad (apto/casa) es obligatoria.");
    }

    public override string ObtenerResumen() => $"{ObtenerRol()}: {NombreCompleto} — {Direccion}, unidad {Unidad}";
}
