using GestorReparaciones.Application.Contract;
using GestorReparaciones.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GestorReparaciones.Api.Controllers;

[Route("api")]
public class CatalogosController : ApiControllerBase
{
    private readonly IPrioridadService _prioridades;
    private readonly IReporteService _reportes;

    public CatalogosController(IPrioridadService prioridades, IReporteService reportes)
    {
        _prioridades = prioridades;
        _reportes = reportes;
    }

    [HttpGet("prioridades")]
    public async Task<IActionResult> Prioridades() => Responder(await _prioridades.ObtenerTodasAsync());

    [HttpGet("especialidades")]
    public IActionResult Especialidades() => Ok(Enum.GetNames<Especialidad>());

    [HttpGet("reportes/resumen")]
    public async Task<IActionResult> Resumen() => Responder(await _reportes.ObtenerResumenAsync());
}
