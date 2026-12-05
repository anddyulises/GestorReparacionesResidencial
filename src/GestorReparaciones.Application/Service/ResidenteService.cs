using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Core;
using GestorReparaciones.Application.Dtos;
using GestorReparaciones.Application.Validations;
using GestorReparaciones.Domain.Entities;
using GestorReparaciones.Domain.Repository;

namespace GestorReparaciones.Application.Service;

public class ResidenteService : ServicioBase<Residente, ResidenteDto>, IResidenteService
{
    private readonly IResidenteRepository _repositorio;
    private readonly ResidenteValidador _validador = new();

    public ResidenteService(IResidenteRepository repositorio) => _repositorio = repositorio;

    protected override string NombreEntidad => "Residente";

    protected override ResidenteDto MapearADto(Residente r) => new(
        r.Id, r.Nombre, r.Apellido, r.NombreCompleto, r.Cedula, r.Telefono, r.Email,
        r.Direccion, r.Unidad, r.Sector, r.Activo, r.Solicitudes.Count);

    public async Task<ResultadoOperacion<IReadOnlyList<ResidenteDto>>> ObtenerTodosAsync(string? busqueda)
    {
        var lista = string.IsNullOrWhiteSpace(busqueda)
            ? await _repositorio.ObtenerTodosAsync()
            : await _repositorio.BuscarAsync(busqueda);
        return ResultadoOperacion<IReadOnlyList<ResidenteDto>>.Ok(MapearLista(lista));
    }

    public async Task<ResultadoOperacion<ResidenteDto>> ObtenerPorIdAsync(int id)
    {
        var r = await _repositorio.ObtenerPorIdAsync(id);
        return r is null ? NoEncontrado<ResidenteDto>(id) : ResultadoOperacion<ResidenteDto>.Ok(MapearADto(r));
    }

    public Task<ResultadoOperacion<ResidenteDto>> CrearAsync(CrearResidenteDto dto) => EjecutarAsync(async () =>
    {
        var errores = _validador.Validar(dto);
        if (errores.Count > 0) return ResultadoOperacion<ResidenteDto>.Fallo("Datos inválidos.", errores);
        if (await _repositorio.ExisteCedulaAsync(dto.Cedula))
            return ResultadoOperacion<ResidenteDto>.Fallo("Ya existe un residente con esa cédula.");

        var residente = new Residente(dto.Nombre, dto.Apellido, dto.Cedula, dto.Telefono, dto.Email,
                                      dto.Direccion, dto.Unidad, dto.Sector);
        await _repositorio.AgregarAsync(residente);
        await _repositorio.GuardarCambiosAsync();
        return ResultadoOperacion<ResidenteDto>.Ok(MapearADto(residente), "Residente registrado.");
    });

    public Task<ResultadoOperacion<ResidenteDto>> ActualizarAsync(int id, ActualizarResidenteDto dto) => EjecutarAsync(async () =>
    {
        var errores = _validador.Validar(dto);
        if (errores.Count > 0) return ResultadoOperacion<ResidenteDto>.Fallo("Datos inválidos.", errores);

        var r = await _repositorio.ObtenerPorIdAsync(id);
        if (r is null) return NoEncontrado<ResidenteDto>(id);
        if (await _repositorio.ExisteCedulaAsync(dto.Cedula, id))
            return ResultadoOperacion<ResidenteDto>.Fallo("Otro residente ya usa esa cédula.");

        r.ActualizarNombre(dto.Nombre, dto.Apellido);
        r.ActualizarContacto(dto.Telefono, dto.Email);
        r.ActualizarDomicilio(dto.Direccion, dto.Unidad, dto.Sector);
        _repositorio.Actualizar(r);
        await _repositorio.GuardarCambiosAsync();
        return ResultadoOperacion<ResidenteDto>.Ok(MapearADto(r), "Residente actualizado.");
    });

    public Task<ResultadoOperacion<ResidenteDto>> DesactivarAsync(int id) => EjecutarAsync(async () =>
    {
        var r = await _repositorio.ObtenerPorIdAsync(id);
        if (r is null) return NoEncontrado<ResidenteDto>(id);
        r.Desactivar();
        await _repositorio.GuardarCambiosAsync();
        return ResultadoOperacion<ResidenteDto>.Ok(MapearADto(r), "Residente desactivado.");
    });
}
