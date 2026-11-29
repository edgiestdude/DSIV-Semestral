using System.ComponentModel.DataAnnotations;

namespace HerramientasVentas.Dtos;

public class CrearOrdenDto
{
    [Range(1, int.MaxValue)]
    public int IdCliente { get; set; }

    [Range(1, int.MaxValue)]
    public int IdMarca { get; set; }

    [Range(1, int.MaxValue)]
    public int? IdEquipo { get; set; }

    [Required, StringLength(100)]
    public string Modelo { get; set; } = string.Empty;

    [StringLength(100)]
    public string Serie { get; set; } = string.Empty;

    [Required]
    public string TipoHerramienta { get; set; } = string.Empty;

    [Required]
    public string EstadoRecepcion { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string FallasReportadas { get; set; } = string.Empty;

    [StringLength(2000)]
    public string NotasRecepcion { get; set; } = string.Empty;
}

public class ActualizarOrdenDto
{
    [StringLength(2000)]
    public string Diagnostico { get; set; } = string.Empty;

    [StringLength(2000)]
    public string TrabajosRealizados { get; set; } = string.Empty;

    [Required, Range(typeof(decimal), "0", "1000000")]
    public decimal? CostoManoObra { get; set; }

    [Required]
    public string Estado { get; set; } = string.Empty;
}
