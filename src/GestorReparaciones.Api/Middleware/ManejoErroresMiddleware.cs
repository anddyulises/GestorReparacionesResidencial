using System.Text.Json;

namespace GestorReparaciones.Api.Middleware;

/// <summary>Captura errores no controlados y devuelve un JSON uniforme (500).</summary>
public class ManejoErroresMiddleware
{
    private readonly RequestDelegate _siguiente;
    private readonly ILogger<ManejoErroresMiddleware> _logger;

    public ManejoErroresMiddleware(RequestDelegate siguiente, ILogger<ManejoErroresMiddleware> logger)
    {
        _siguiente = siguiente;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _siguiente(contexto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
            contexto.Response.ContentType = "application/json";
            var cuerpo = new { exito = false, mensaje = "Ocurrió un error interno en el servidor.", errores = new[] { ex.Message } };
            await contexto.Response.WriteAsync(JsonSerializer.Serialize(cuerpo));
        }
    }
}
