using GestorReparaciones.Application.Core;
using GestorReparaciones.Application.Dtos;
using GestorReparaciones.Domain.Enums;

namespace GestorReparaciones.Application.Contract;

public interface IResidenteService
{
    Task<ResultadoOperacion<IReadOnlyList<ResidenteDto>>> ObtenerTodosAsync(string? busqueda);
    Task<ResultadoOperacion<ResidenteDto>> ObtenerPorIdAsync(int id);
    Task<ResultadoOperacion<ResidenteDto>> CrearAsync(CrearResidenteDto dto);
    Task<ResultadoOperacion<ResidenteDto>> ActualizarAsync(int id, ActualizarResidenteDto dto);
    Task<ResultadoOperacion<ResidenteDto>> DesactivarAsync(int id);
}

public interface ITecnicoService
{
    Task<ResultadoOperacion<IReadOnlyList<TecnicoDto>>> ObtenerTodosAsync();
    Task<ResultadoOperacion<IReadOnlyList<TecnicoDto>>> ObtenerDisponiblesAsync(Especialidad? especialidad);
    Task<ResultadoOperacion<TecnicoDto>> ObtenerPorIdAsync(int id);
    Task<ResultadoOperacion<TecnicoDto>> CrearAsync(CrearTecnicoDto dto);
    Task<ResultadoOperacion<TecnicoDto>> ActualizarAsync(int id, ActualizarTecnicoDto dto);
    Task<ResultadoOperacion<TecnicoDto>> DesactivarAsync(int id);
    Task<ResultadoOperacion<CotizacionDto>> CotizarAsync(int id, decimal horas, decimal materiales, int? prioridadId);
}

public interface ISolicitudService
{
    Task<ResultadoOperacion<IReadOnlyList<SolicitudDto>>> ObtenerAsync(FiltroSolicitudesDto filtro);
    Task<ResultadoOperacion<SolicitudDetalleDto>> ObtenerDetalleAsync(int id);
    Task<ResultadoOperacion<SolicitudDetalleDto>> CrearAsync(CrearSolicitudDto dto);
    Task<ResultadoOperacion<SolicitudDetalleDto>> AsignarTecnicoAsync(int id, AsignarTecnicoDto dto);
    Task<ResultadoOperacion<SolicitudDetalleDto>> IniciarTrabajoAsync(int id, IniciarTrabajoDto dto);
    Task<ResultadoOperacion<SolicitudDetalleDto>> CompletarAsync(int id, CompletarSolicitudDto dto);
    Task<ResultadoOperacion<SolicitudDetalleDto>> CancelarAsync(int id, CancelarSolicitudDto dto);
    Task<ResultadoOperacion<SolicitudDetalleDto>> CambiarPrioridadAsync(int id, CambiarPrioridadDto dto);
}

public interface IPrioridadService
{
    Task<ResultadoOperacion<IReadOnlyList<PrioridadDto>>> ObtenerTodasAsync();
}

public interface IReporteService
{
    Task<ResultadoOperacion<ResumenDto>> ObtenerResumenAsync();
}
