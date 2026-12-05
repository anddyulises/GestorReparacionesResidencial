using GestorReparaciones.Domain.Entities;
using GestorReparaciones.Domain.Enums;
using GestorReparaciones.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GestorReparaciones.Infrastructure.Seed;

/// <summary>Crea la base de datos (con reintentos) y carga datos de demostración.</summary>
public static class DbInicializador
{
    public static async Task InicializarAsync(IServiceProvider servicios, int intentos = 15)
    {
        using var scope = servicios.CreateScope();
        var contexto = scope.ServiceProvider.GetRequiredService<GestorReparacionesContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInicializador");

        for (var i = 1; i <= intentos; i++)
        {
            try
            {
                await contexto.Database.EnsureCreatedAsync();
                break;
            }
            catch (Exception ex) when (i < intentos)
            {
                // En Docker, SQL Server tarda unos segundos en aceptar conexiones.
                logger.LogWarning("Base de datos no disponible (intento {Intento}/{Total}): {Mensaje}", i, intentos, ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(4));
            }
        }

        if (await contexto.Residentes.AnyAsync()) return;
        await CargarDemoAsync(contexto);
        logger.LogInformation("Datos de demostración cargados.");
    }

    private static async Task CargarDemoAsync(GestorReparacionesContext ctx)
    {
        var prioridades = await ctx.Prioridades.ToDictionaryAsync(p => p.Nombre);

        // Se usan los distintos constructores sobrecargados del dominio.
        var residentes = new List<Residente>
        {
            new("María", "Pérez", "001-1234567-8", "809-555-1234", "maria.perez@correo.com", "Av. Sarasota #45", "A-301", "Bella Vista"),
            new("Luis", "Rodríguez", "001-2345678-9", "829-555-2233", "Av. Sarasota #45", "B-102"),
            new("Carmen", "Santos", "402-3456789-0", "849-555-7788", "carmen.s@correo.com", "Av. Sarasota #45", "C-504", "Bella Vista"),
            new("José", "Martínez", "031-4567890-1", "809-555-9090", "Av. Sarasota #45", "A-105"),
        };
        var tecnicos = new List<Tecnico>
        {
            new("Pedro", "Castillo", "001-9876543-2", "809-555-1010", "pedro.castillo@correo.com", Especialidad.Plomeria, 650m),
            new("Ana", "Ruiz", "402-8765432-1", "829-555-2020", "ana.ruiz@correo.com", Especialidad.Electricidad, 750m),
            new("Ramón", "Féliz", "001-7654321-0", "849-555-3030", Especialidad.Climatizacion),
            new("Julia", "Díaz", "223-6543210-9", "809-555-4040", "julia.diaz@correo.com", Especialidad.General, 450m),
        };
        ctx.Residentes.AddRange(residentes);
        ctx.Tecnicos.AddRange(tecnicos);
        await ctx.SaveChangesAsync();

        var s1 = residentes[0].CrearSolicitud("Fuga en el lavamanos", "El lavamanos del baño principal gotea sin parar.", Especialidad.Plomeria, prioridades["Alta"]);
        var s2 = residentes[1].CrearSolicitud("Breaker se dispara", "El breaker de la cocina se baja cada vez que uso el microondas.", Especialidad.Electricidad, prioridades["Urgente"]);
        var s3 = residentes[2].CrearSolicitud("Aire no enfría", "El aire acondicionado de la habitación enciende pero no enfría.", Especialidad.Climatizacion, prioridades["Media"]);
        var s4 = residentes[3].CrearSolicitud("Puerta del clóset", "La puerta corrediza del clóset se salió del riel.", prioridades["Baja"]);
        await ctx.SaveChangesAsync();

        // s1: ciclo completo hasta Completada
        s1.AsignarTecnico(tecnicos[0]);
        await ctx.SaveChangesAsync();
        s1.IniciarTrabajo("Empaque del grifo desgastado");
        await ctx.SaveChangesAsync();
        s1.Reparacion!.AgregarMaterial(125m, 2);
        s1.Completar(1.5m, 0m, "Se reemplazaron empaques y se ajustó la llave.");

        // s2: en proceso; s3: asignada; s4: pendiente
        s2.AsignarTecnico(tecnicos[1]);
        await ctx.SaveChangesAsync();
        s2.IniciarTrabajo("Circuito sobrecargado, revisar cableado");
        s3.AsignarTecnico(tecnicos[2]);
        await ctx.SaveChangesAsync();
    }
}
