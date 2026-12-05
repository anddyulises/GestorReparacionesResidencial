using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Core;
using GestorReparaciones.Application.Dtos;
using GestorReparaciones.Domain.Entities;
using GestorReparaciones.Domain.Repository;

namespace GestorReparaciones.Application.Service;

public class PrioridadService : ServicioBase<Prioridad, PrioridadDto>, IPrioridadService
{
    private readonly IPrioridadRepository _repositorio;
    public PrioridadService(IPrioridadRepository repositorio) => _repositorio = repositorio;

    protected override string NombreEntidad => "Prioridad";

    protected override PrioridadDto MapearADto(Prioridad p) =>
        new(p.Id, p.Nombre, p.Nivel, p.RecargoPorcentaje, p.TiempoRespuestaHoras);

    public async Task<ResultadoOperacion<IReadOnlyList<PrioridadDto>>> ObtenerTodasAsync() =>
        ResultadoOperacion<IReadOnlyList<PrioridadDto>>.Ok(
            MapearLista((await _repositorio.ObtenerTodosAsync()).OrderBy(p => p.Nivel)));
}
