using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Core;
using GestorReparaciones.Application.Dtos;
using GestorReparaciones.Application.Validations;
using GestorReparaciones.Domain.Entities;
using GestorReparaciones.Domain.Repository;

namespace GestorReparaciones.Application.Service;

public class SolicitudService : ServicioBase<Solicitud, SolicitudDto>, ISolicitudService
{
    private readonly ISolicitudRepository _solicitudes;
    private readonly IResidenteRepository _residentes;
    private readonly ITecnicoRepository _tecnicos;
    private readonly IPrioridadRepository _prioridades;
    private readonly SolicitudValidador _validador = new();
    private readonly CompletarSolicitudValidador _validadorCompletar = new();

    public SolicitudService(ISolicitudRepository solicitudes, IResidenteRepository residentes,
                            ITecnicoRepository tecnicos, IPrioridadRepository prioridades)
    {
        _solicitudes = solicitudes;
        _residentes = residentes;
        _tecnicos = tecnicos;
        _prioridades = prioridades;
    }

    protected override string NombreEntidad => "Solicitud";

    protected override SolicitudDto MapearADto(Solicitud s) => new(
        s.Id, s.Titulo, s.Categoria, s.Estado,
        s.PrioridadId, s.Prioridad?.Nombre ?? "", s.Prioridad?.Nivel ?? 0,
        s.ResidenteId, s.Residente?.NombreCompleto ?? "", s.Residente?.Unidad ?? "",
        s.TecnicoId, s.Tecnico?.NombreCompleto,
        s.FechaCreacion, s.FechaLimite, s.EstaVencida,
        s.Reparacion?.Finalizada == true ? s.Reparacion.CostoTotal : null);

    private SolicitudDetalleDto MapearDetalle(Solicitud s)
    {
        ReparacionDto? reparacion = s.Reparacion is null ? null : new ReparacionDto(
            s.Reparacion.Id, s.Reparacion.SolicitudId, s.Reparacion.TecnicoId,
            s.Reparacion.Tecnico?.NombreCompleto ?? s.Tecnico?.NombreCompleto ?? "",
            s.Reparacion.Diagnostico, s.Reparacion.Observaciones, s.Reparacion.TarifaAplicada,
            s.Reparacion.HorasTrabajadas, s.Reparacion.CostoManoObra, s.Reparacion.CostoMateriales,
            s.Reparacion.Recargo, s.Reparacion.CostoTotal, s.Reparacion.FechaInicio, s.Reparacion.FechaFin);

        var historial = s.Historial
            .OrderBy(h => h.FechaCreacion)
            .Select(h => new HistorialDto(h.FechaCreacion, h.EstadoAnterior, h.EstadoNuevo, h.Comentario))
            .ToList();

        return new SolicitudDetalleDto(MapearADto(s), s.Descripcion, s.FechaCierre, reparacion, historial);
    }

    public async Task<ResultadoOperacion<IReadOnlyList<SolicitudDto>>> ObtenerAsync(FiltroSolicitudesDto f)
    {
        var lista = await _solicitudes.ObtenerFiltradasAsync(f.Estado, f.PrioridadId, f.ResidenteId, f.TecnicoId);
        return ResultadoOperacion<IReadOnlyList<SolicitudDto>>.Ok(MapearLista(lista));
    }

    public async Task<ResultadoOperacion<SolicitudDetalleDto>> ObtenerDetalleAsync(int id)
    {
        var s = await _solicitudes.ObtenerDetalleAsync(id);
        return s is null ? NoEncontrado<SolicitudDetalleDto>(id) : ResultadoOperacion<SolicitudDetalleDto>.Ok(MapearDetalle(s));
    }

    public Task<ResultadoOperacion<SolicitudDetalleDto>> CrearAsync(CrearSolicitudDto dto) => EjecutarAsync(async () =>
    {
        var errores = _validador.Validar(dto);
        if (errores.Count > 0) return ResultadoOperacion<SolicitudDetalleDto>.Fallo("Datos inválidos.", errores);

        var residente = await _residentes.ObtenerPorIdAsync(dto.ResidenteId);
        if (residente is null) return ResultadoOperacion<SolicitudDetalleDto>.NoEncontrado("Residente", dto.ResidenteId);
        var prioridad = await _prioridades.ObtenerPorIdAsync(dto.PrioridadId);
        if (prioridad is null) return ResultadoOperacion<SolicitudDetalleDto>.NoEncontrado("Prioridad", dto.PrioridadId);

        // El residente crea la solicitud (método sobrecargado de Residente).
        var solicitud = residente.CrearSolicitud(dto.Titulo, dto.Descripcion, dto.Categoria, prioridad);
        await _solicitudes.AgregarAsync(solicitud);
        await _solicitudes.GuardarCambiosAsync();
        return await DetalleActualizado(solicitud.Id, "Solicitud registrada.");
    });

    public Task<ResultadoOperacion<SolicitudDetalleDto>> AsignarTecnicoAsync(int id, AsignarTecnicoDto dto) =>
        Operar(id, async s =>
        {
            var tecnico = await _tecnicos.ObtenerPorIdAsync(dto.TecnicoId);
            if (tecnico is null) return ResultadoOperacion<SolicitudDetalleDto>.NoEncontrado("Técnico", dto.TecnicoId);
            s.AsignarTecnico(tecnico);
            return null;
        }, "Técnico asignado.");

    public Task<ResultadoOperacion<SolicitudDetalleDto>> IniciarTrabajoAsync(int id, IniciarTrabajoDto dto) =>
        Operar(id, s => { s.IniciarTrabajo(dto.Diagnostico); return Task.FromResult<ResultadoOperacion<SolicitudDetalleDto>?>(null); },
               "Trabajo iniciado.");

    public Task<ResultadoOperacion<SolicitudDetalleDto>> CompletarAsync(int id, CompletarSolicitudDto dto)
    {
        var errores = _validadorCompletar.Validar(dto);
        if (errores.Count > 0)
            return Task.FromResult(ResultadoOperacion<SolicitudDetalleDto>.Fallo("Datos inválidos.", errores));

        return Operar(id, s =>
        {
            // Se usa la sobrecarga con o sin observaciones.
            if (string.IsNullOrWhiteSpace(dto.Observaciones))
                s.Completar(dto.HorasTrabajadas, dto.CostoMateriales);
            else
                s.Completar(dto.HorasTrabajadas, dto.CostoMateriales, dto.Observaciones);
            return Task.FromResult<ResultadoOperacion<SolicitudDetalleDto>?>(null);
        }, "Solicitud completada.");
    }

    public Task<ResultadoOperacion<SolicitudDetalleDto>> CancelarAsync(int id, CancelarSolicitudDto dto) =>
        Operar(id, s => { s.Cancelar(dto.Motivo); return Task.FromResult<ResultadoOperacion<SolicitudDetalleDto>?>(null); },
               "Solicitud cancelada.");

    public Task<ResultadoOperacion<SolicitudDetalleDto>> CambiarPrioridadAsync(int id, CambiarPrioridadDto dto) =>
        Operar(id, async s =>
        {
            var prioridad = await _prioridades.ObtenerPorIdAsync(dto.PrioridadId);
            if (prioridad is null) return ResultadoOperacion<SolicitudDetalleDto>.NoEncontrado("Prioridad", dto.PrioridadId);
            s.CambiarPrioridad(prioridad);
            return null;
        }, "Prioridad actualizada.");

    /// <summary>
    /// Plantilla común: carga la solicitud, aplica la acción de dominio, guarda y devuelve el detalle.
    /// La acción puede devolver un resultado fallido para cortar la operación.
    /// </summary>
    private Task<ResultadoOperacion<SolicitudDetalleDto>> Operar(
        int id, Func<Solicitud, Task<ResultadoOperacion<SolicitudDetalleDto>?>> accion, string mensaje) =>
        EjecutarAsync(async () =>
        {
            var s = await _solicitudes.ObtenerDetalleAsync(id);
            if (s is null) return NoEncontrado<SolicitudDetalleDto>(id);

            var corte = await accion(s);
            if (corte is not null) return corte;

            await _solicitudes.GuardarCambiosAsync();
            return await DetalleActualizado(id, mensaje);
        });

    private async Task<ResultadoOperacion<SolicitudDetalleDto>> DetalleActualizado(int id, string mensaje)
    {
        var s = await _solicitudes.ObtenerDetalleAsync(id);
        return s is null ? NoEncontrado<SolicitudDetalleDto>(id) : ResultadoOperacion<SolicitudDetalleDto>.Ok(MapearDetalle(s), mensaje);
    }
}
