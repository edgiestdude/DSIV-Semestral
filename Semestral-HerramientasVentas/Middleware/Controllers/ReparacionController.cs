using Microsoft.AspNetCore.Mvc;
using HerramientasVentas.Services;
using HerramientasVentas.Dtos;
using HerramientasVentas.Data;
using HerramientasVentas.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HerramientasVentas.Controllers;

[ApiController]
[Route("api")]
public class ReparacionController : ControllerBase
{
    private readonly IReparacionService _servicio;
    private readonly IDbContextFactory<HerramientasVentasDbContext> _factory;

    public ReparacionController(IReparacionService servicio, IDbContextFactory<HerramientasVentasDbContext> factory)
    {
        _servicio = servicio;
        _factory = factory;
    }

    // ---------- Inventario físico de herramientas ----------
    [HttpGet("inventario-herramientas")]
    public IActionResult InventarioHerramientas()
    {
        using var db = _factory.CreateDbContext();
        // Se consultan herramientas y existencias por separado para evitar errores
        // de traducción del LEFT JOIN de EF Core en distintas versiones/proveedores.
        var herramientas = db.Herramientas.AsNoTracking()
            .Select(h => new { h.Id, h.Nombre, h.Marca, h.Tipo, h.Precio })
            .ToList();
        var existencias = db.InventarioHerramientas.AsNoTracking()
            .ToDictionary(i => i.IdHerramienta);

        var datos = herramientas.Select(h =>
        {
            existencias.TryGetValue(h.Id, out var stock);
            return new
            {
                h.Id,
                h.Nombre,
                h.Marca,
                h.Tipo,
                h.Precio,
                cantidadDisponible = stock?.CantidadDisponible ?? 0,
                cantidadVendida = stock?.CantidadVendida ?? 0,
                totalVendido = stock?.TotalVendido ?? 0m
            };
        }).OrderBy(x => x.Nombre).ToList();
        return Ok(datos);
    }

    [HttpPost("inventario-herramientas/{id:int}/entrada")]
    public IActionResult RegistrarEntradaHerramienta(int id, [FromBody] CantidadHerramientaDto dto)
    {
        if (dto.Cantidad <= 0) return BadRequest(new { error = "La cantidad debe ser mayor que cero." });
        using var db = _factory.CreateDbContext();
        if (!db.Herramientas.Any(h => h.Id == id)) return NotFound(new { error = "Herramienta no encontrada." });
        var stock = db.InventarioHerramientas.FirstOrDefault(x => x.IdHerramienta == id);
        if (stock == null)
        {
            stock = new InventarioHerramienta { IdHerramienta = id, CantidadDisponible = dto.Cantidad, CantidadVendida = 0, TotalVendido = 0m };
            db.InventarioHerramientas.Add(stock);
        }
        else stock.CantidadDisponible += dto.Cantidad;
        db.Movimientos.Add(new Movimiento { Tipo = "Entrada de inventario", Referencia = "H-" + id, Descripcion = $"Ingreso de {dto.Cantidad} unidad(es) al inventario.", Responsable = "Administrador", Fecha = DateTime.UtcNow });
        db.SaveChanges();
        return Ok(new { stock.CantidadDisponible, stock.CantidadVendida });
    }

    [HttpPost("inventario-herramientas/{id:int}/venta")]
    public IActionResult RegistrarVentaHerramienta(int id, [FromBody] CantidadHerramientaDto dto)
    {
        if (dto.Cantidad <= 0) return BadRequest(new { error = "La cantidad vendida debe ser mayor que cero." });
        using var db = _factory.CreateDbContext();
        var herramienta = db.Herramientas.FirstOrDefault(h => h.Id == id);
        if (herramienta == null) return NotFound(new { error = "Herramienta no encontrada." });
        var stock = db.InventarioHerramientas.FirstOrDefault(x => x.IdHerramienta == id);
        if (stock == null || stock.CantidadDisponible < dto.Cantidad)
            return BadRequest(new { error = "No hay suficientes unidades disponibles para realizar esta venta." });
        stock.CantidadDisponible -= dto.Cantidad;
        stock.CantidadVendida += dto.Cantidad;
        var totalVenta = herramienta.Precio * dto.Cantidad;
        stock.TotalVendido += totalVenta;
        db.Movimientos.Add(new Movimiento { Tipo = "Venta de herramienta", Referencia = "H-" + id, Descripcion = $"Venta de {dto.Cantidad} unidad(es) de {herramienta.Nombre} · {herramienta.Marca} · {herramienta.Tipo} a {herramienta.Precio:C} por unidad. Total: {(herramienta.Precio * dto.Cantidad):C}.", Responsable = "Administrador", Fecha = DateTime.UtcNow });
        db.SaveChanges();
        return Ok(new { herramienta.Id, stock.CantidadDisponible, stock.CantidadVendida, totalVenta, totalVendidoAcumulado = stock.TotalVendido });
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

    // Crea un cliente escrito desde el formulario de nueva orden.
    [HttpPost("clientes")]
    public IActionResult CrearCliente([FromBody] CrearClienteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Telefono) || string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest(new { error = "Nombre, teléfono y correo electrónico son obligatorios." });
        using var db = _factory.CreateDbContext();
        var nombre = dto.Nombre.Trim();
        var existente = db.Clientes.FirstOrDefault(c => c.Nombre.ToLower() == nombre.ToLower());
        if (existente != null) return Ok(existente);
        var cliente = new Cliente
        {
            Nombre = nombre,
            Telefono = dto.Telefono.Trim(),
            Email = dto.Email.Trim(),
            Direccion = dto.Direccion?.Trim() ?? "",
            FechaRegistro = DateTime.UtcNow
        };
        db.Clientes.Add(cliente);
        db.SaveChanges();
        return Ok(cliente);
    }

    // Actualiza los datos de un cliente existente.
    [HttpPut("clientes/{id:int}")]
    public IActionResult ActualizarCliente(int id, [FromBody] CrearClienteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Telefono) || string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest(new { error = "Nombre, teléfono y correo electrónico son obligatorios." });

        using var db = _factory.CreateDbContext();
        var cliente = db.Clientes.FirstOrDefault(c => c.Id == id);
        if (cliente == null) return NotFound(new { error = "Cliente no encontrado." });

        var nombre = dto.Nombre.Trim();
        if (db.Clientes.Any(c => c.Id != id && c.Nombre.ToLower() == nombre.ToLower()))
            return Conflict(new { error = "Ya existe un cliente con ese nombre." });

        cliente.Nombre = nombre;
        cliente.Telefono = dto.Telefono.Trim();
        cliente.Email = dto.Email.Trim();
        cliente.Direccion = dto.Direccion?.Trim() ?? "";
        db.SaveChanges();
        return Ok(cliente);
    }

    // Crea una marca escrita desde el formulario de nueva orden.
    [HttpPost("marcas")]
    public IActionResult CrearMarca([FromBody] CrearMarcaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NombreMarca)) return BadRequest(new { error = "El nombre de la marca es obligatorio." });
        using var db = _factory.CreateDbContext();
        var nombre = dto.NombreMarca.Trim();
        var existente = db.Marcas.FirstOrDefault(m => m.NombreMarca.ToLower() == nombre.ToLower());
        if (existente != null) return Ok(existente);
        var marca = new Marca { NombreMarca = nombre };
        db.Marcas.Add(marca);
        db.SaveChanges();
        return Ok(marca);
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

public class CrearClienteDto
{
    [Required, StringLength(100)]
    [RegularExpression(@"^\s*\p{L}[\p{L}\s'.\-]+$", ErrorMessage = "El nombre solo puede contener letras y espacios (sin números) y debe tener al menos 2 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(20)]
    // Más de 7 dígitos en total; solo se permiten números, espacios, +, guiones y paréntesis.
    [RegularExpression(@"^\s*\+?(?=(?:\D*\d){8,})[\d\s\-()]+$", ErrorMessage = "El teléfono debe tener más de 7 dígitos y solo puede contener números, espacios, +, guiones y paréntesis.")]
    public string Telefono { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;
    [StringLength(200)]
    public string? Direccion { get; set; }
}
public class CrearMarcaDto { [StringLength(50, ErrorMessage = "La marca no puede superar los 50 caracteres.")] public string NombreMarca { get; set; } = string.Empty; }

public class CantidadHerramientaDto { [Range(1, 1000000)] public int Cantidad { get; set; } }
