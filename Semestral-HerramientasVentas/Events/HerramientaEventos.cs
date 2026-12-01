using HerramientasVentas.Models;
using HerramientasVentas.Data;
using Microsoft.EntityFrameworkCore;
using HerramientasVentas.Services;

namespace HerramientasVentas.Events;

// ===================== PROGRAMACIÓN ORIENTADA A EVENTOS =====================

/// <summary>Datos que viajan con cada evento.</summary>
public class HerramientaEventArgs : EventArgs
{
    public Herramienta Herramienta { get; }
    public string Accion { get; }

    public HerramientaEventArgs(Herramienta herramienta, string accion)
    {
        Herramienta = herramienta;
        Accion = accion;
    }
}

/// <summary>Suscriptor: reacciona a los eventos que dispara el servicio.</summary>
public class HerramientaEventosLogger
{
    private readonly ILogger<HerramientaEventosLogger> _logger;
    private readonly IDbContextFactory<HerramientasVentasDbContext> _factory;

    public HerramientaEventosLogger(ILogger<HerramientaEventosLogger> logger, IDbContextFactory<HerramientasVentasDbContext> factory)
    { _logger = logger; _factory = factory; }

    public void Suscribir(IHerramientaService servicio)
    {
        servicio.HerramientaCreada += AlOcurrirEvento;
        servicio.HerramientaActualizada += AlOcurrirEvento;
        servicio.HerramientaEliminada += AlOcurrirEvento;
    }

    private void AlOcurrirEvento(object? sender, HerramientaEventArgs e)
    {
        _logger.LogInformation("EVENTO [{Accion}] -> #{Id} {Nombre} {Marca} ({Tipo}) ${Precio}",
            e.Accion, e.Herramienta.Id, e.Herramienta.Nombre, e.Herramienta.Marca,
            e.Herramienta.Tipo, e.Herramienta.Precio);
        try
        {
            using var db = _factory.CreateDbContext();
            db.Movimientos.Add(new Movimiento
            {
                Tipo = "Herramienta " + e.Accion.ToLowerInvariant(),
                Referencia = "H-" + e.Herramienta.Id,
                Descripcion = $"{e.Herramienta.Nombre} · {e.Herramienta.Marca} · {e.Herramienta.Tipo} · {e.Herramienta.Precio:C}",
                Responsable = "Administrador",
                Fecha = DateTime.UtcNow
            });
            db.SaveChanges();
        }
        catch (Exception ex) { _logger.LogError(ex, "No se pudo registrar el movimiento de herramienta en el historial."); }
    }
}
