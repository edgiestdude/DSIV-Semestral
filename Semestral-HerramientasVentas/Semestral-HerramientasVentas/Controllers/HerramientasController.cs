using HerramientasVentas.Dtos;
using HerramientasVentas.Models;
using HerramientasVentas.Services;
using Microsoft.AspNetCore.Mvc;

namespace HerramientasVentas.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HerramientasController : ControllerBase
{
    private readonly IHerramientaService _servicio;

    public HerramientasController(IHerramientaService servicio) => _servicio = servicio;


    /// <summary>GET: lista herramientas (filtros opcionales por nombre y marca).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Herramienta>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Herramienta>> Get([FromQuery] string? nombre, [FromQuery] string? marca)
        => Ok(_servicio.Listar(nombre, marca));

    /// <summary>GET: nombres distintos de herramientas.</summary>
    [HttpGet("nombres")]
    public ActionResult<IEnumerable<string>> GetNombres() => Ok(_servicio.ListarNombres());

    /// <summary>GET: marcas disponibles de una herramienta.</summary>
    [HttpGet("marcas")]
    public ActionResult<IEnumerable<string>> GetMarcas([FromQuery] string nombre)
        => Ok(_servicio.ListarMarcas(nombre));

    /// <summary>GET: una herramienta por Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Herramienta), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Herramienta> GetPorId(int id) => Ok(_servicio.ObtenerPorId(id));

    /// <summary>POST: crea una herramienta.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Herramienta), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Herramienta> Post([FromBody] HerramientaDto dto)
    {
        var creada = _servicio.Crear(dto);
        return CreatedAtAction(nameof(GetPorId), new { id = creada.Id }, creada);
    }

    /// <summary>PUT: actualiza una herramienta existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Herramienta), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Herramienta> Put(int id, [FromBody] HerramientaDto dto)
        => Ok(_servicio.Actualizar(id, dto));

    /// <summary>DELETE: elimina una herramienta.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        _servicio.Eliminar(id);
        return NoContent();
    }
}