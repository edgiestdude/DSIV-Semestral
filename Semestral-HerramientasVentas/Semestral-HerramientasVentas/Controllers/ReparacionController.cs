using Microsoft.AspNetCore.Mvc;
using HerramientasVentas.Services;
using HerramientasVentas.Dtos;

namespace HerramientasVentas.Controllers;

[ApiController]
[Route("api")]
public class ReparacionController : ControllerBase
{
    private readonly IReparacionService _servicio;

    public ReparacionController(IReparacionService servicio)
    {
        _servicio = servicio;
    }

    // ---------- Consultas ----------
    [HttpGet("clientes")]
    public IActionResult Clientes()
    {
        return Ok(_servicio.ListarClientes());
    }

    [HttpGet("marcas")]
    public IActionResult Marcas()
    {
        return Ok(_servicio.ListarMarcas());
    }

    [HttpGet("equipos")]
    public IActionResult Equipos()
    {
        return Ok(_servicio.ListarEquipos());
    }

    [HttpGet("maquinas")]
    public IActionResult Maquinas()
    {
        return Ok(_servicio.ListarMaquinas());
    }

    [HttpGet("alquileres")]
    public IActionResult Alquileres()
    {
        return Ok(_servicio.ListarAlquileres());
    }

    [HttpGet("historial")]
    public IActionResult Historial()
    {
        return Ok(_servicio.Historial());
    }

    [HttpGet("ordenes")]
    public IActionResult Ordenes()
    {
        return Ok(_servicio.Listar());
    }

    [HttpGet("ordenes/{id:int}")]
    public IActionResult Orden(int id)
    {
        return Ok(_servicio.Obtener(id));
    }

    // ---------- Escritura ----------
    [HttpPost("ordenes")]
    public IActionResult Crear(CrearOrdenDto dto)
    {
        var orden = _servicio.Crear(dto);
        return CreatedAtAction(nameof(Orden), new { id = orden.Id }, orden);
    }

    [HttpPut("ordenes/{id:int}")]
    public IActionResult Actualizar(int id, ActualizarOrdenDto dto)
    {
        return Ok(_servicio.Actualizar(id, dto));
    }
}
