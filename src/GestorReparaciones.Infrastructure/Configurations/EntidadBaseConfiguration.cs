using GestorReparaciones.Domain.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestorReparaciones.Infrastructure.Configurations;

/// <summary>
/// Configuración abstracta común a todas las tablas (clave y auditoría).
/// Las derivadas implementan ConfigurarEntidad() con lo específico de cada tabla.
/// </summary>
public abstract class EntidadBaseConfiguration<T> : IEntityTypeConfiguration<T> where T : EntidadBase
{
    protected abstract string NombreTabla { get; }

    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.ToTable(NombreTabla);
        builder.HasKey(e => e.Id);
        builder.Property(e => e.FechaCreacion).IsRequired();
        builder.Property(e => e.Activo).IsRequired();
        ConfigurarEntidad(builder);
    }

    protected abstract void ConfigurarEntidad(EntityTypeBuilder<T> builder);
}

/// <summary>Configuración abstracta para las tablas de personas (Residentes y Técnicos).</summary>
public abstract class PersonaConfiguration<T> : EntidadBaseConfiguration<T> where T : Persona
{
    protected override void ConfigurarEntidad(EntityTypeBuilder<T> builder)
    {
        builder.Property(p => p.Nombre).HasMaxLength(60).IsRequired();
        builder.Property(p => p.Apellido).HasMaxLength(60).IsRequired();
        builder.Property(p => p.Cedula).HasMaxLength(13).IsRequired();
        builder.HasIndex(p => p.Cedula).IsUnique();
        builder.Property(p => p.Telefono).HasMaxLength(20).IsRequired();
        builder.Property(p => p.Email).HasMaxLength(120);
        builder.Ignore(p => p.NombreCompleto);
        ConfigurarPersona(builder);
    }

    protected abstract void ConfigurarPersona(EntityTypeBuilder<T> builder);
}
