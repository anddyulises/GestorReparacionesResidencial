using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Core;
using GestorReparaciones.Application.Dtos;
using GestorReparaciones.Application.Validations;
using GestorReparaciones.Domain.Entities;
using GestorReparaciones.Domain.Enums;
using GestorReparaciones.Domain.Repository;

namespace GestorReparaciones.Application.Service;

public class TecnicoService : ServicioBase<Tecnico, TecnicoDto>, ITecnicoService
{
    private readonly ITecnicoRepository _repositorio;
    private readonly IPrioridadRepository _prioridades;
    private readonly TecnicoValidador _validador = new();

    public TecnicoService(ITecnicoRepository repositorio, IPrioridadRepository prioridades)
    {
        _repositorio = repositorio;
        _prioridades = prioridades;
    }

    protected override string NombreEntidad => "Técnico";

    protected override TecnicoDto MapearADto(Tecnico t) => new(
        t.Id, t.Nombre, t.Apellido, t.NombreCompleto, t.Cedula, t.Telefono, t.Email,
        t.Especialidad, t.TarifaPorHora, t.Disponible, t.Activo,
        t.Solicitudes.Count(s => !s.EstaCerrada));

    public async Task<ResultadoOperacion<IReadOnlyList<TecnicoDto>>> ObtenerTodosAsync() =>
        ResultadoOperacion<IReadOnlyList<TecnicoDto>>.Ok(MapearLista(await _repositorio.ObtenerTodosAsync()));

    public async Task<ResultadoOperacion<IReadOnlyList<TecnicoDto>>> ObtenerDisponiblesAsync(Especialidad? especialidad)
    {
        var lista = especialidad.HasValue
            ? await _repositorio.ObtenerDisponiblesAsync(especialidad.Value)
            : await _repositorio.ObtenerDisponiblesAsync();
        return ResultadoOperacion<IReadOnlyList<TecnicoDto>>.Ok(MapearLista(lista));
    }

    public async Task<ResultadoOperacion<TecnicoDto>> ObtenerPorIdAsync(int id)
    {
        var t = await _repositorio.ObtenerPorIdAsync(id);
        return t is null ? NoEncontrado<TecnicoDto>(id) : ResultadoOperacion<TecnicoDto>.Ok(MapearADto(t));
    }

    public Task<ResultadoOperacion<TecnicoDto>> CrearAsync(CrearTecnicoDto dto) => EjecutarAsync(async () =>
    {
        var errores = _validador.Validar(dto);
        if (errores.Count > 0) return ResultadoOperacion<TecnicoDto>.Fallo("Datos inválidos.", errores);
        if (await _repositorio.ExisteCedulaAsync(dto.Cedula))
            return ResultadoOperacion<TecnicoDto>.Fallo("Ya existe un técnico con esa cédula.");

        // Se elige el constructor según si se indicó tarifa (uso de constructores sobrecargados).
        var tecnico = dto.TarifaPorHora.HasValue
            ? new Tecnico(dto.Nombre, dto.Apellido, dto.Cedula, dto.Telefono, dto.Email, dto.Especialidad, dto.TarifaPorHora.Value)
            : new Tecnico(dto.Nombre, dto.Apellido, dto.Cedula, dto.Telefono, dto.Especialidad);
        if (!dto.TarifaPorHora.HasValue && !string.IsNullOrWhiteSpace(dto.Email))
            tecnico.ActualizarContacto(dto.Telefono, dto.Email);

        await _repositorio.AgregarAsync(tecnico);
        await _repositorio.GuardarCambiosAsync();
        return ResultadoOperacion<TecnicoDto>.Ok(MapearADto(tecnico), "Técnico registrado.");
    });

    public Task<ResultadoOperacion<TecnicoDto>> ActualizarAsync(int id, ActualizarTecnicoDto dto) => EjecutarAsync(async () =>
    {
        var errores = _validador.Validar(dto);
        if (errores.Count > 0) return ResultadoOperacion<TecnicoDto>.Fallo("Datos inválidos.", errores);

        var t = await _repositorio.ObtenerPorIdAsync(id);
        if (t is null) return NoEncontrado<TecnicoDto>(id);
        if (await _repositorio.ExisteCedulaAsync(dto.Cedula, id))
            return ResultadoOperacion<TecnicoDto>.Fallo("Otro técnico ya usa esa cédula.");

        t.ActualizarNombre(dto.Nombre, dto.Apellido);
        t.ActualizarContacto(dto.Telefono, dto.Email);
        t.ActualizarPerfil(dto.Especialidad, dto.TarifaPorHora ?? t.TarifaPorHora);
        t.CambiarDisponibilidad(dto.Disponible);
        _repositorio.Actualizar(t);
        await _repositorio.GuardarCambiosAsync();
        return ResultadoOperacion<TecnicoDto>.Ok(MapearADto(t), "Técnico actualizado.");
    });

    public Task<ResultadoOperacion<TecnicoDto>> DesactivarAsync(int id) => EjecutarAsync(async () =>
    {
        var t = await _repositorio.ObtenerPorIdAsync(id);
        if (t is null) return NoEncontrado<TecnicoDto>(id);
        t.Desactivar();
        await _repositorio.GuardarCambiosAsync();
        return ResultadoOperacion<TecnicoDto>.Ok(MapearADto(t), "Técnico desactivado.");
    });

    public Task<ResultadoOperacion<CotizacionDto>> CotizarAsync(int id, decimal horas, decimal materiales, int? prioridadId) =>
        EjecutarAsync(async () =>
        {
            var t = await _repositorio.ObtenerPorIdAsync(id);
            if (t is null) return NoEncontrado<CotizacionDto>(id);

            Prioridad? prioridad = null;
            if (prioridadId.HasValue)
            {
                prioridad = await _prioridades.ObtenerPorIdAsync(prioridadId.Value);
                if (prioridad is null) return ResultadoOperacion<CotizacionDto>.NoEncontrado("Prioridad", prioridadId.Value);
            }

            // Uso de las tres sobrecargas de Tecnico.CalcularCosto
            var cotizacion = new CotizacionDto(
                t.Id, t.NombreCompleto, horas, materiales,
                t.CalcularCosto(horas),
                t.CalcularCosto(horas, materiales),
                prioridad?.Nombre,
                prioridad is null ? null : t.CalcularCosto(horas, materiales, prioridad));
            return ResultadoOperacion<CotizacionDto>.Ok(cotizacion);
        });
}
