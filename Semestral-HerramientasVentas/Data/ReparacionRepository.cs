using HerramientasVentas.Models;

namespace HerramientasVentas.Data;

// ===================== CAPA DE DATOS =====================

public interface IReparacionRepository
{
    IEnumerable<Cliente> ObtenerClientes();
    IEnumerable<Marca> ObtenerMarcas();
    IEnumerable<Equipo> ObtenerEquipos();
    IEnumerable<Maquina> ObtenerMaquinas();
    IEnumerable<Alquiler> ObtenerAlquileres();
    IEnumerable<OrdenTrabajo> ObtenerTodas();
    IEnumerable<Movimiento> ObtenerHistorial();
    OrdenTrabajo? ObtenerPorId(int id);
    OrdenTrabajo Agregar(OrdenTrabajo orden);
    OrdenTrabajo? Actualizar(int id, Func<OrdenTrabajo, OrdenTrabajo> modificar);
}

// Repositorio temporal en memoria. No contiene conexión a base de datos.
public class ReparacionRepository : IReparacionRepository
{
    private readonly object _lock = new();
    private readonly List<OrdenTrabajo> _ordenes = new();
    private readonly List<Movimiento> _historial = new();
    private int _siguienteId = 1;

    // Datos iniciales de ejemplo.
    private readonly Cliente[] _clientes =
    {
        new() { Id = 1, Nombre = "Cliente demo", Telefono = "555-0100", Email = "demo@example.invalid", Direccion = "Dirección demo", FechaRegistro = DateTime.UtcNow },
    };

    private readonly Marca[] _marcas =
    {
        new() { Id = 1, NombreMarca = "Bosch" },
        new() { Id = 2, NombreMarca = "DeWalt" },
        new() { Id = 3, NombreMarca = "Truper" },
    };

    private readonly Equipo[] _equipos =
    {
        new() { Id = 1, Marca = "Bosch", Modelo = "GBH 2-28", Serie = "DEMO-001" },
    };

    private readonly Maquina[] _maquinas =
    {
        new() { Id = 1, Codigo = "MAQ-001", Nombre = "Taladro industrial", Marca = "Bosch", Modelo = "GBH 2-28", Estado = "Disponible", PrecioDia = 25 },
        new() { Id = 2, Codigo = "MAQ-002", Nombre = "Sierra circular", Marca = "DeWalt", Modelo = "DWE575", Estado = "Alquilada", PrecioDia = 30 },
    };

    private readonly Alquiler[] _alquileres =
    {
        new() { Id = 1, Codigo = "ALQ-001", Cliente = "Cliente demo", Maquina = "Sierra circular DeWalt", FechaInicio = "2026-11-26", FechaDevolucion = "2026-11-30", Estado = "Activo", Total = 120 },
    };

    public IEnumerable<Cliente> ObtenerClientes()
    {
        return _clientes.Select(Clonar).ToList();
    }

    public IEnumerable<Marca> ObtenerMarcas()
    {
        return _marcas.Select(Clonar).ToList();
    }

    public IEnumerable<Equipo> ObtenerEquipos()
    {
        return _equipos.Select(Clonar).ToList();
    }

    public IEnumerable<Maquina> ObtenerMaquinas()
    {
        return _maquinas.Select(Clonar).ToList();
    }

    public IEnumerable<Alquiler> ObtenerAlquileres()
    {
        return _alquileres.Select(Clonar).ToList();
    }

    public IEnumerable<OrdenTrabajo> ObtenerTodas()
    {
        lock (_lock) return _ordenes.Select(Clonar).ToList();
    }

    public IEnumerable<Movimiento> ObtenerHistorial()
    {
        lock (_lock) return _historial.Select(Clonar).ToList();
    }

    public OrdenTrabajo? ObtenerPorId(int id)
    {
        lock (_lock)
        {
            var orden = _ordenes.Find(o => o.Id == id);
            return orden is null ? null : Clonar(orden);
        }
    }

    public OrdenTrabajo Agregar(OrdenTrabajo orden)
    {
        lock (_lock)
        {
            orden.Id = _siguienteId++;
            orden.NumeroOrden = $"OT-{orden.Id:D6}";
            _ordenes.Add(Clonar(orden));
            RegistrarHistorial(orden, "Nueva orden");
            return orden;
        }
    }

    // La lectura, validación del estado y escritura se realizan bajo el mismo lock.
    public OrdenTrabajo? Actualizar(int id, Func<OrdenTrabajo, OrdenTrabajo> modificar)
    {
        lock (_lock)
        {
            int indice = _ordenes.FindIndex(o => o.Id == id);
            if (indice < 0) return null;

            var orden = modificar(Clonar(_ordenes[indice]));
            _ordenes[indice] = Clonar(orden);
            RegistrarHistorial(orden, "Actualización");
            return orden;
        }
    }

    private void RegistrarHistorial(OrdenTrabajo orden, string tipo)
    {
        _historial.Add(new Movimiento
        {
            Id = _historial.Count + 1,
            Tipo = tipo,
            Referencia = orden.NumeroOrden,
            Descripcion = $"{orden.Cliente}: {orden.Estado}",
            Responsable = "Sin autenticar (demo)",
            Fecha = DateTime.UtcNow
        });
    }

    // Copias para evitar modificar los datos internos desde otras capas.
    private static Cliente Clonar(Cliente dato) => new()
    {
        Id = dato.Id,
        Nombre = dato.Nombre,
        Telefono = dato.Telefono,
        Email = dato.Email,
        Direccion = dato.Direccion,
        FechaRegistro = dato.FechaRegistro,
    };

    private static Marca Clonar(Marca dato) => new()
    {
        Id = dato.Id,
        NombreMarca = dato.NombreMarca,
    };

    private static Equipo Clonar(Equipo dato) => new()
    {
        Id = dato.Id,
        Marca = dato.Marca,
        Modelo = dato.Modelo,
        Serie = dato.Serie,
    };

    private static Maquina Clonar(Maquina dato) => new()
    {
        Id = dato.Id,
        Codigo = dato.Codigo,
        Nombre = dato.Nombre,
        Marca = dato.Marca,
        Modelo = dato.Modelo,
        Estado = dato.Estado,
        PrecioDia = dato.PrecioDia,
    };

    private static Alquiler Clonar(Alquiler dato) => new()
    {
        Id = dato.Id,
        Codigo = dato.Codigo,
        Cliente = dato.Cliente,
        Maquina = dato.Maquina,
        FechaInicio = dato.FechaInicio,
        FechaDevolucion = dato.FechaDevolucion,
        Estado = dato.Estado,
        Total = dato.Total,
    };

    private static Movimiento Clonar(Movimiento dato) => new()
    {
        Id = dato.Id,
        Tipo = dato.Tipo,
        Referencia = dato.Referencia,
        Descripcion = dato.Descripcion,
        Responsable = dato.Responsable,
        Fecha = dato.Fecha,
    };

    private static OrdenTrabajo Clonar(OrdenTrabajo dato) => new()
    {
        Id = dato.Id,
        NumeroOrden = dato.NumeroOrden,
        IdCliente = dato.IdCliente,
        Cliente = dato.Cliente,
        IdMarca = dato.IdMarca,
        Marca = dato.Marca,
        IdEquipo = dato.IdEquipo,
        Modelo = dato.Modelo,
        Serie = dato.Serie,
        TipoHerramienta = dato.TipoHerramienta,
        EstadoRecepcion = dato.EstadoRecepcion,
        FallasReportadas = dato.FallasReportadas,
        NotasRecepcion = dato.NotasRecepcion,
        FechaIngreso = dato.FechaIngreso,
        FechaActualizacion = dato.FechaActualizacion,
        Estado = dato.Estado,
        Diagnostico = dato.Diagnostico,
        TrabajosRealizados = dato.TrabajosRealizados,
        CostoManoObra = dato.CostoManoObra,
        Total = dato.Total,
        FechaEntrega = dato.FechaEntrega,
    };

}
