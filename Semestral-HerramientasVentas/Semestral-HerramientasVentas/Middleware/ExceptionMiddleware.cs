using System.Net;
using System.Text.Json;
using HerramientasVentas.Exceptions;

namespace HerramientasVentas.Middleware;

/// <summary>Manejo centralizado de excepciones: convierte cada excepción en una respuesta HTTP JSON.</summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NoEncontradoException ex) { await Responder(context, HttpStatusCode.NotFound, ex.Message); }
        catch (ConflictoException ex)    { await Responder(context, HttpStatusCode.Conflict, ex.Message); }
        catch (ValidacionException ex)   { await Responder(context, HttpStatusCode.BadRequest, ex.Message); }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            await Responder(context, HttpStatusCode.InternalServerError, "Ocurrió un error interno en el servidor.");
        }
    }

    private static Task Responder(HttpContext context, HttpStatusCode codigo, string mensaje)
    {
        context.Response.StatusCode = (int)codigo;
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(new { error = mensaje }));
    }
}
