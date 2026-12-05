using GestorReparaciones.Domain.Repository;
using GestorReparaciones.Infrastructure.Context;
using GestorReparaciones.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestorReparaciones.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfraestructura(this IServiceCollection services, IConfiguration configuracion)
    {
        var cadena = configuracion.GetConnectionString("GestorReparaciones")
                     ?? throw new InvalidOperationException("Falta la cadena de conexión 'GestorReparaciones'.");

        services.AddDbContext<GestorReparacionesContext>(o =>
            o.UseSqlServer(cadena, sql => sql.EnableRetryOnFailure(5)));

        services.AddScoped<IResidenteRepository, ResidenteRepository>();
        services.AddScoped<ITecnicoRepository, TecnicoRepository>();
        services.AddScoped<ISolicitudRepository, SolicitudRepository>();
        services.AddScoped<IPrioridadRepository, PrioridadRepository>();
        services.AddScoped<IReparacionRepository, ReparacionRepository>();
        return services;
    }
}
