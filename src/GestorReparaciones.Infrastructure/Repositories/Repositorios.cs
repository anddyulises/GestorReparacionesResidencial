using GestorReparaciones.Domain.Entities;
using GestorReparaciones.Domain.Enums;
using GestorReparaciones.Domain.Repository;
using GestorReparaciones.Infrastructure.Context;
using GestorReparaciones.Infrastructure.Core;
using Microsoft.EntityFrameworkCore;

namespace GestorReparaciones.Infrastructure.Repositories;

public class ResidenteRepository : RepositorioBase<Residente>, IResidenteRepository
{
    public ResidenteRepository(GestorReparacionesContext contexto) : base(contexto) { }

    protected override IQueryable<Residente> Consulta() =>
        Entidades.Include(r => r.Solicitudes).OrderBy(r => r.Apellido).ThenBy(r => r.Nombre);

    public async Task<IReadOnlyList<Residente>> BuscarAsync(string texto)
    {
        texto = texto.Trim();
        return await Consulta()
            .Where(r => r.Nombre.Contains(texto) || r.Apellido.Contains(texto) ||
                        r.Cedula.Contains(texto) || r.Unidad.Contains(texto))
            .ToListAsync();
    }

    public Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null) =>
        Entidades.AnyAsync(r => r.Cedula == cedula.Trim() && (excluirId == null || r.Id != excluirId));
}

public class TecnicoRepository : RepositorioBase<Tecnico>, ITecnicoRepository
{
    public TecnicoRepository(GestorReparacionesContext contexto) : base(contexto) { }

    protected override IQueryable<Tecnico> Consulta() =>
        Entidades.Include(t => t.Solicitudes).OrderBy(t => t.Apellido).ThenBy(t => t.Nombre);

    public async Task<IReadOnlyList<Tecnico>> ObtenerDisponiblesAsync() =>
        await Consulta().Where(t => t.Activo && t.Disponible).ToListAsync();

    public async Task<IReadOnlyList<Tecnico>> ObtenerDisponiblesAsync(Especialidad especialidad) =>
        await Consulta()
            .Where(t => t.Activo && t.Disponible &&
                        (especialidad == Especialidad.General || t.Especialidad == especialidad || t.Especialidad == Especialidad.General))
            .ToListAsync();

    public Task<bool> ExisteCedulaAsync(string cedula, int? excluirId = null) =>
        Entidades.AnyAsync(t => t.Cedula == cedula.Trim() && (excluirId == null || t.Id != excluirId));
}

public class SolicitudRepository : RepositorioBase<Solicitud>, ISolicitudRepository
{
    public SolicitudRepository(GestorReparacionesContext contexto) : base(contexto) { }

    protected override IQueryable<Solicitud> Consulta() =>
        Entidades.Include(s => s.Residente)
                 .Include(s => s.Tecnico)
                 .Include(s => s.Prioridad)
                 .Include(s => s.Reparacion);

    public Task<Solicitud?> ObtenerDetalleAsync(int id) =>
        Consulta()
            .Include(s => s.Reparacion!).ThenInclude(r => r.Tecnico)
            .Include(s => s.Historial)
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<IReadOnlyList<Solicitud>> ObtenerFiltradasAsync(EstadoSolicitud? estado, int? prioridadId, int? residenteId, int? tecnicoId)
    {
        var consulta = Consulta();
        if (estado.HasValue) consulta = consulta.Where(s => s.Estado == estado.Value);
        if (prioridadId.HasValue) consulta = consulta.Where(s => s.PrioridadId == prioridadId.Value);
        if (residenteId.HasValue) consulta = consulta.Where(s => s.ResidenteId == residenteId.Value);
        if (tecnicoId.HasValue) consulta = consulta.Where(s => s.TecnicoId == tecnicoId.Value);

        return await consulta
            .OrderByDescending(s => s.Prioridad!.Nivel)
            .ThenByDescending(s => s.FechaCreacion)
            .ToListAsync();
    }
}

public class PrioridadRepository : RepositorioBase<Prioridad>, IPrioridadRepository
{
    public PrioridadRepository(GestorReparacionesContext contexto) : base(contexto) { }
}

public class ReparacionRepository : RepositorioBase<Reparacion>, IReparacionRepository
{
    public ReparacionRepository(GestorReparacionesContext contexto) : base(contexto) { }

    protected override IQueryable<Reparacion> Consulta() => Entidades.Include(r => r.Tecnico).Include(r => r.Solicitud);

    public async Task<IReadOnlyList<Reparacion>> ObtenerFinalizadasAsync(DateTime? desde = null, DateTime? hasta = null)
    {
        var consulta = Consulta().Where(r => r.FechaFin != null);
        if (desde.HasValue) consulta = consulta.Where(r => r.FechaFin >= desde.Value);
        if (hasta.HasValue) consulta = consulta.Where(r => r.FechaFin <= hasta.Value);
        return await consulta.OrderByDescending(r => r.FechaFin).ToListAsync();
    }
}
