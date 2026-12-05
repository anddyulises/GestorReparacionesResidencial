using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestorReparaciones.Api.Controllers;

[Route("api/solicitudes")]
public class SolicitudesController : ApiControllerBase
{
    private readonly ISolicitudService _servicio;
    public SolicitudesController(ISolicitudService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroSolicitudesDto filtro) => Responder(await _servicio.ObtenerAsync(filtro));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) => Responder(await _servicio.ObtenerDetalleAsync(id));

    [HttpPost]
    public async Task<IActionResult> Crear(CrearSolicitudDto dto) =>
        Responder(await _servicio.CrearAsync(dto), nameof(Obtener), d => new { id = d.Solicitud.Id });

    [HttpPost("{id:int}/asignar")]
    public async Task<IActionResult> Asignar(int id, AsignarTecnicoDto dto) => Responder(await _servicio.AsignarTecnicoAsync(id, dto));

    [HttpPost("{id:int}/iniciar")]
    public async Task<IActionResult> Iniciar(int id, IniciarTrabajoDto dto) => Responder(await _servicio.IniciarTrabajoAsync(id, dto));

    [HttpPost("{id:int}/completar")]
    public async Task<IActionResult> Completar(int id, CompletarSolicitudDto dto) => Responder(await _servicio.CompletarAsync(id, dto));

    [HttpPost("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(int id, CancelarSolicitudDto dto) => Responder(await _servicio.CancelarAsync(id, dto));

    [HttpPut("{id:int}/prioridad")]
    public async Task<IActionResult> CambiarPrioridad(int id, CambiarPrioridadDto dto) => Responder(await _servicio.CambiarPrioridadAsync(id, dto));
}
