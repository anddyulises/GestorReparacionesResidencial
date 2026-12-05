using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Core;
using GestorReparaciones.Application.Dtos;
using GestorReparaciones.Domain.Enums;
using GestorReparaciones.Domain.Repository;

namespace GestorReparaciones.Application.Service;

public class ReporteService : IReporteService
{
    private readonly ISolicitudRepository _solicitudes;
    private readonly ITecnicoRepository _tecnicos;
    private readonly IResidenteRepository _residentes;

    public ReporteService(ISolicitudRepository solicitudes, ITecnicoRepository tecnicos, IResidenteRepository residentes)
    {
        _solicitudes = solicitudes;
        _tecnicos = tecnicos;
        _residentes = residentes;
    }

    public async Task<ResultadoOperacion<ResumenDto>> ObtenerResumenAsync()
    {
        var todas = await _solicitudes.ObtenerFiltradasAsync(null, null, null, null);
        var completadas = todas.Where(s => s.Estado == EstadoSolicitud.Completada && s.Reparacion is not null).ToList();
        var costoTotal = completadas.Sum(s => s.Reparacion!.CostoTotal);

        var resumen = new ResumenDto(
            TotalSolicitudes: todas.Count,
            Abiertas: todas.Count(s => !s.EstaCerrada),
            Vencidas: todas.Count(s => s.EstaVencida),
            Completadas: completadas.Count,
            CostoTotalReparaciones: costoTotal,
            CostoPromedio: completadas.Count == 0 ? 0 : Math.Round(costoTotal / completadas.Count, 2),
            PorEstado: Enum.GetValues<EstadoSolicitud>()
                .Select(e => new ConteoDto(e.ToString(), todas.Count(s => s.Estado == e))).ToList(),
            PorPrioridad: todas.GroupBy(s => s.Prioridad?.Nombre ?? "—")
                .Select(g => new ConteoDto(g.Key, g.Count())).OrderByDescending(c => c.Cantidad).ToList(),
            PorCategoria: todas.GroupBy(s => s.Categoria.ToString())
                .Select(g => new ConteoDto(g.Key, g.Count())).OrderByDescending(c => c.Cantidad).ToList(),
            TecnicosDisponibles: (await _tecnicos.ObtenerDisponiblesAsync()).Count,
            Residentes: (await _residentes.ObtenerTodosAsync()).Count(r => r.Activo));

        return ResultadoOperacion<ResumenDto>.Ok(resumen);
    }
}
