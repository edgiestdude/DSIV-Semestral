namespace HerramientasVentas.Models;

/// <summary>Entidad de dominio: una herramienta con su marca, tipo y precio.</summary>
public class Herramienta
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;   // Ej: Martillo
    public string Marca { get; set; } = string.Empty;    // Ej: Stanley
    public string Tipo { get; set; } = string.Empty;     // Ej: Carpintero
    public decimal Precio { get; set; }
}
