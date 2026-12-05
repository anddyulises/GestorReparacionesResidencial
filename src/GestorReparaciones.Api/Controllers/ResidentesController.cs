using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestorReparaciones.Api.Controllers;

[Route("api/residentes")]
public class ResidentesController : ApiControllerBase
{
    private readonly IResidenteService _servicio;
    public ResidentesController(IResidenteService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? buscar) => Responder(await _servicio.ObtenerTodosAsync(buscar));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) => Responder(await _servicio.ObtenerPorIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Crear(CrearResidenteDto dto) =>
        Responder(await _servicio.CrearAsync(dto), nameof(Obtener), r => new { id = r.Id });

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarResidenteDto dto) => Responder(await _servicio.ActualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id) => Responder(await _servicio.DesactivarAsync(id));
}
