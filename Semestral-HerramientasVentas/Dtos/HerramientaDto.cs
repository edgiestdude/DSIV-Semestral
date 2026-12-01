using System.ComponentModel.DataAnnotations;

namespace HerramientasVentas.Dtos;

/// <summary>Datos de entrada (POST / PUT) con validación.</summary>
public class HerramientaDto
{
    [Required(ErrorMessage = "El nombre de la herramienta es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "La marca debe tener entre 2 y 50 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El tipo debe tener entre 2 y 50 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "El precio debe ser mayor que 0 y menor o igual a 1,000,000.")]
    public decimal Precio { get; set; }
}
