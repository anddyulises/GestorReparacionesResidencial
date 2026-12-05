using GestorReparaciones.Domain.Core;
using GestorReparaciones.Domain.Exceptions;

namespace GestorReparaciones.Domain.Entities;

/// <summary>Trabajo realizado por un técnico sobre una solicitud, con su desglose de costos.</summary>
public class Reparacion : EntidadBase
{
    public int SolicitudId { get; private set; }
    public Solicitud? Solicitud { get; private set; }

    public int TecnicoId { get; private set; }
    public Tecnico? Tecnico { get; private set; }

    public string Diagnostico { get; private set; } = string.Empty;
    public string? Observaciones { get; private set; }

    public decimal TarifaAplicada { get; private set; }
    public decimal HorasTrabajadas { get; private set; }
    public decimal CostoManoObra { get; private set; }
    public decimal CostoMateriales { get; private set; }
    public decimal Recargo { get; private set; }
    public decimal CostoTotal { get; private set; }

    public DateTime FechaInicio { get; private set; }
    public DateTime? FechaFin { get; private set; }

    public bool Finalizada => FechaFin.HasValue;

    protected Reparacion() { } // Requerido por EF Core

    public Reparacion(int solicitudId, int tecnicoId, string diagnostico, decimal tarifaAplicada)
    {
        SolicitudId = solicitudId;
        TecnicoId = tecnicoId;
        Diagnostico = diagnostico?.Trim() ?? string.Empty;
        TarifaAplicada = tarifaAplicada;
        FechaInicio = DateTime.UtcNow;
        Validar();
    }

    // ===== Sobrecarga de métodos: registrar materiales =====

    /// <summary>Agrega un monto global de materiales.</summary>
    public void AgregarMaterial(decimal costo)
    {
        if (Finalizada) throw new DomainException("La reparación ya fue finalizada.");
        if (costo <= 0) throw new DomainException("El costo del material debe ser mayor que cero.");
        CostoMateriales += costo;
        MarcarModificado();
    }

    /// <summary>Agrega materiales por costo unitario y cantidad.</summary>
    public void AgregarMaterial(decimal costoUnitario, int cantidad)
    {
        if (cantidad <= 0) throw new DomainException("La cantidad debe ser mayor que cero.");
        AgregarMaterial(costoUnitario * cantidad);
    }

    // ===== Sobrecarga de métodos: finalizar =====

    public void Finalizar(decimal horasTrabajadas, decimal recargoPorcentaje)
        => Finalizar(horasTrabajadas, recargoPorcentaje, null);

    public void Finalizar(decimal horasTrabajadas, decimal recargoPorcentaje, string? observaciones)
    {
        if (Finalizada) throw new DomainException("La reparación ya fue finalizada.");
        if (horasTrabajadas <= 0) throw new DomainException("Las horas trabajadas deben ser mayores que cero.");

        HorasTrabajadas = horasTrabajadas;
        CostoManoObra = Math.Round(horasTrabajadas * TarifaAplicada, 2);
        var subtotal = CostoManoObra + CostoMateriales;
        Recargo = Math.Round(subtotal * recargoPorcentaje / 100m, 2);
        CostoTotal = subtotal + Recargo;
        Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
        FechaFin = DateTime.UtcNow;
        MarcarModificado();
    }

    public TimeSpan Duracion() => (FechaFin ?? DateTime.UtcNow) - FechaInicio;

    public override void Validar()
    {
        if (TecnicoId <= 0) throw new DomainException("La reparación necesita un técnico.");
        if (Diagnostico.Length < 5) throw new DomainException("El diagnóstico debe tener al menos 5 caracteres.");
        if (TarifaAplicada <= 0) throw new DomainException("La tarifa aplicada debe ser mayor que cero.");
    }

    public override string ObtenerResumen() =>
        Finalizada
            ? $"Reparación de solicitud #{SolicitudId}: {HorasTrabajadas} h, total RD${CostoTotal:N2}"
            : $"Reparación de solicitud #{SolicitudId} en curso: {Diagnostico}";
}
