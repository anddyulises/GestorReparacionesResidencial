using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Dtos;
using GestorReparaciones.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GestorReparaciones.Api.Controllers;

[Route("api/tecnicos")]
public class TecnicosController : ApiControllerBase
{
    private readonly ITecnicoService _servicio;
    public TecnicosController(ITecnicoService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar() => Responder(await _servicio.ObtenerTodosAsync());

    [HttpGet("disponibles")]
    public async Task<IActionResult> Disponibles([FromQuery] Especialidad? especialidad) =>
        Responder(await _servicio.ObtenerDisponiblesAsync(especialidad));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) => Responder(await _servicio.ObtenerPorIdAsync(id));

    [HttpGet("{id:int}/cotizacion")]
    public async Task<IActionResult> Cotizar(int id, [FromQuery] decimal horas, [FromQuery] decimal materiales = 0, [FromQuery] int? prioridadId = null) =>
        Responder(await _servicio.CotizarAsync(id, horas, materiales, prioridadId));

    [HttpPost]
    public async Task<IActionResult> Crear(CrearTecnicoDto dto) =>
        Responder(await _servicio.CrearAsync(dto), nameof(Obtener), t => new { id = t.Id });

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarTecnicoDto dto) => Responder(await _servicio.ActualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id) => Responder(await _servicio.DesactivarAsync(id));
}
