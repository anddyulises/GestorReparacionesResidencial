using GestorReparaciones.Domain.Core;
using GestorReparaciones.Domain.Enums;
using GestorReparaciones.Domain.Exceptions;

namespace GestorReparaciones.Domain.Entities;

/// <summary>Profesional que atiende las solicitudes de reparación.</summary>
public class Tecnico : Persona
{
    public const decimal TarifaPorDefecto = 500m; // RD$ por hora

    public Especialidad Especialidad { get; private set; }
    public decimal TarifaPorHora { get; private set; }
    public bool Disponible { get; private set; } = true;

    public ICollection<Solicitud> Solicitudes { get; private set; } = new List<Solicitud>();
    public ICollection<Reparacion> Reparaciones { get; private set; } = new List<Reparacion>();

    protected Tecnico() { } // Requerido por EF Core

    // Constructor con tarifa por defecto.
    public Tecnico(string nombre, string apellido, string cedula, string telefono, Especialidad especialidad)
        : this(nombre, apellido, cedula, telefono, null, especialidad, TarifaPorDefecto) { }

    // Sobrecarga de constructor: con correo y tarifa propia.
    public Tecnico(string nombre, string apellido, string cedula, string telefono, string? email,
                   Especialidad especialidad, decimal tarifaPorHora)
        : base(nombre, apellido, cedula, telefono, email)
    {
        Especialidad = especialidad;
        TarifaPorHora = tarifaPorHora;
        Validar();
    }

    public bool PuedeAtender(Especialidad categoria) =>
        Especialidad == Especialidad.General || categoria == Especialidad.General || Especialidad == categoria;

    public void CambiarDisponibilidad(bool disponible)
    {
        Disponible = disponible;
        MarcarModificado();
    }

    public void ActualizarPerfil(Especialidad especialidad, decimal tarifaPorHora)
    {
        Especialidad = especialidad;
        TarifaPorHora = tarifaPorHora;
        MarcarModificado();
        Validar();
    }

    // ===== Sobrecarga de métodos: cálculo de costo estimado =====

    /// <summary>Solo mano de obra.</summary>
    public decimal CalcularCosto(decimal horas)
    {
        if (horas <= 0) throw new DomainException("Las horas deben ser mayores que cero.");
        return Math.Round(horas * TarifaPorHora, 2);
    }

    /// <summary>Mano de obra + materiales.</summary>
    public decimal CalcularCosto(decimal horas, decimal materiales)
    {
        if (materiales < 0) throw new DomainException("El costo de materiales no puede ser negativo.");
        return CalcularCosto(horas) + materiales;
    }

    /// <summary>Mano de obra + materiales + recargo según la prioridad.</summary>
    public decimal CalcularCosto(decimal horas, decimal materiales, Prioridad prioridad)
    {
        var subtotal = CalcularCosto(horas, materiales);
        return subtotal + prioridad.CalcularRecargo(subtotal);
    }

    public override void Desactivar()
    {
        base.Desactivar();
        Disponible = false; // Un técnico inactivo deja de recibir trabajos.
    }

    public override string ObtenerRol() => "Técnico";

    public override void Validar()
    {
        base.Validar();
        if (TarifaPorHora <= 0) throw new DomainException("La tarifa por hora debe ser mayor que cero.");
    }

    public override string ObtenerResumen() =>
        $"{ObtenerRol()}: {NombreCompleto} — {Especialidad}, RD${TarifaPorHora:N2}/h, {(Disponible ? "disponible" : "no disponible")}";
}
