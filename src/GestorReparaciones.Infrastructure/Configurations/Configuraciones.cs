using GestorReparaciones.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorReparaciones.Infrastructure.Configurations;

public class ResidenteConfiguration : PersonaConfiguration<Residente>
{
    protected override string NombreTabla => "Residentes";

    protected override void ConfigurarPersona(EntityTypeBuilder<Residente> builder)
    {
        builder.Property(r => r.Direccion).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Unidad).HasMaxLength(20).IsRequired();
        builder.Property(r => r.Sector).HasMaxLength(80);
    }
}

public class TecnicoConfiguration : PersonaConfiguration<Tecnico>
{
    protected override string NombreTabla => "Tecnicos";

    protected override void ConfigurarPersona(EntityTypeBuilder<Tecnico> builder)
    {
        builder.Property(t => t.Especialidad).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.TarifaPorHora).HasPrecision(12, 2);
    }
}

public class PrioridadConfiguration : EntidadBaseConfiguration<Prioridad>
{
    protected override string NombreTabla => "Prioridades";

    protected override void ConfigurarEntidad(EntityTypeBuilder<Prioridad> builder)
    {
        builder.Property(p => p.Nombre).HasMaxLength(30).IsRequired();
        builder.HasIndex(p => p.Nombre).IsUnique();
        builder.Property(p => p.RecargoPorcentaje).HasPrecision(5, 2);

        // Catálogo inicial de prioridades guardado en la base de datos.
        var fecha = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        builder.HasData(
            new { Id = 1, Nombre = "Baja", Nivel = 1, RecargoPorcentaje = 0m, TiempoRespuestaHoras = 120, FechaCreacion = fecha, Activo = true },
            new { Id = 2, Nombre = "Media", Nivel = 2, RecargoPorcentaje = 0m, TiempoRespuestaHoras = 72, FechaCreacion = fecha, Activo = true },
            new { Id = 3, Nombre = "Alta", Nivel = 3, RecargoPorcentaje = 15m, TiempoRespuestaHoras = 24, FechaCreacion = fecha, Activo = true },
            new { Id = 4, Nombre = "Urgente", Nivel = 4, RecargoPorcentaje = 30m, TiempoRespuestaHoras = 4, FechaCreacion = fecha, Activo = true });
    }
}

public class SolicitudConfiguration : EntidadBaseConfiguration<Solicitud>
{
    protected override string NombreTabla => "Solicitudes";

    protected override void ConfigurarEntidad(EntityTypeBuilder<Solicitud> builder)
    {
        builder.Property(s => s.Titulo).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Descripcion).HasMaxLength(1000).IsRequired();
        builder.Property(s => s.Categoria).HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.Estado).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(s => s.Estado);
        builder.Ignore(s => s.EstaCerrada);
        builder.Ignore(s => s.EstaVencida);

        builder.HasOne(s => s.Residente).WithMany(r => r.Solicitudes)
               .HasForeignKey(s => s.ResidenteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Tecnico).WithMany(t => t.Solicitudes)
               .HasForeignKey(s => s.TecnicoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Prioridad).WithMany()
               .HasForeignKey(s => s.PrioridadId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Reparacion).WithOne(r => r.Solicitud)
               .HasForeignKey<Reparacion>(r => r.SolicitudId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(s => s.Historial).WithOne()
               .HasForeignKey(h => h.SolicitudId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ReparacionConfiguration : EntidadBaseConfiguration<Reparacion>
{
    protected override string NombreTabla => "Reparaciones";

    protected override void ConfigurarEntidad(EntityTypeBuilder<Reparacion> builder)
    {
        builder.Property(r => r.Diagnostico).HasMaxLength(500).IsRequired();
        builder.Property(r => r.Observaciones).HasMaxLength(500);
        builder.Property(r => r.TarifaAplicada).HasPrecision(12, 2);
        builder.Property(r => r.HorasTrabajadas).HasPrecision(6, 2);
        builder.Property(r => r.CostoManoObra).HasPrecision(12, 2);
        builder.Property(r => r.CostoMateriales).HasPrecision(12, 2);
        builder.Property(r => r.Recargo).HasPrecision(12, 2);
        builder.Property(r => r.CostoTotal).HasPrecision(12, 2);
        builder.Ignore(r => r.Finalizada);

        builder.HasOne(r => r.Tecnico).WithMany(t => t.Reparaciones)
               .HasForeignKey(r => r.TecnicoId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class HistorialEstadoConfiguration : EntidadBaseConfiguration<HistorialEstado>
{
    protected override string NombreTabla => "HistorialEstados";

    protected override void ConfigurarEntidad(EntityTypeBuilder<HistorialEstado> builder)
    {
        builder.Property(h => h.EstadoAnterior).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.EstadoNuevo).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.Comentario).HasMaxLength(300);
    }
}
