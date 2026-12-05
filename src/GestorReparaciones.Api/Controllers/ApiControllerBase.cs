using GestorReparaciones.Application.Core;
using Microsoft.AspNetCore.Mvc;

namespace GestorReparaciones.Api.Controllers;

/// <summary>Controlador abstracto que traduce ResultadoOperacion a códigos HTTP.</summary>
[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult Responder<T>(ResultadoOperacion<T> resultado)
    {
        if (resultado.Exito) return Ok(resultado);
        return resultado.TipoError switch
        {
            TipoError.NoEncontrado => NotFound(resultado),
            _ => BadRequest(resultado)
        };
    }

    // Sobrecarga: responde 201 Created con la ruta del recurso nuevo.
    protected IActionResult Responder<T>(ResultadoOperacion<T> resultado, string accionConsulta, Func<T, object> rutaValores)
    {
        if (!resultado.Exito || resultado.Datos is null) return Responder(resultado);
        return CreatedAtAction(accionConsulta, rutaValores(resultado.Datos), resultado);
    }
}
