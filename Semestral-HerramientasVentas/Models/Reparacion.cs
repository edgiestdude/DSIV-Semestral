namespace HerramientasVentas.Models;

// ===================== ENTIDADES DE REPARACIÓN =====================

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}

public class Marca
{
    public int Id { get; set; }
    public string NombreMarca { get; set; } = string.Empty;
}

public class Equipo
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
}

public class Maquina
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public decimal PrecioDia { get; set; }
}

public class Alquiler
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Cliente { get; set; } = string.Empty;
    public string Maquina { get; set; } = string.Empty;
    public string FechaInicio { get; set; } = string.Empty;
    public string FechaDevolucion { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
}

public class Movimiento
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}

public class OrdenTrabajo
{
    public int Id { get; set; }
    public string NumeroOrden { get; set; } = string.Empty;
    public int IdCliente { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public int IdMarca { get; set; }
    public string Marca { get; set; } = string.Empty;
    public int? IdEquipo { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string TipoHerramienta { get; set; } = string.Empty;
    public string EstadoRecepcion { get; set; } = string.Empty;
    public string FallasReportadas { get; set; } = string.Empty;
    public string NotasRecepcion { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public string TrabajosRealizados { get; set; } = string.Empty;
    public decimal CostoManoObra { get; set; }
    public decimal Total { get; set; }
    public DateTime? FechaEntrega { get; set; }
}
