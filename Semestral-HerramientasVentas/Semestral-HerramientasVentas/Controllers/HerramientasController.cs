[ApiController]
[Route("api/[controller]")]          // -> /api/herramientas
[Produces("application/json")]
public class HerramientasController : ControllerBase
{
    /// <summary>POST: crea una herramienta.</summary>   // este comentario aparece en Swagger
    [HttpPost]
    [ProducesResponseType(typeof(Herramienta), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Herramienta> Post([FromBody] HerramientaDto dto) { ... }
}