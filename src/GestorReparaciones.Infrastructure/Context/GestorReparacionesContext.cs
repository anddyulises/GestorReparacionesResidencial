using GestorReparaciones.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestorReparaciones.Infrastructure.Context;

/// <summary>Contexto de Entity Framework Core: puente entre el dominio y SQL Server.</summary>
public class GestorReparacionesContext : DbContext
{
    public GestorReparacionesContext(DbContextOptions<GestorReparacionesContext> options) : base(options) { }

    public DbSet<Residente> Residentes => Set<Residente>();
    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
    public DbSet<Reparacion> Reparaciones => Set<Reparacion>();
    public DbSet<Prioridad> Prioridades => Set<Prioridad>();
    public DbSet<HistorialEstado> HistorialEstados => Set<HistorialEstado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas las clases IEntityTypeConfiguration de este ensamblado.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestorReparacionesContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
