using HerramientasVentas.Models;

namespace HerramientasVentas.Data;

// ===================== CAPA DE DATOS =====================

public interface IHerramientaRepository
{
    IEnumerable<Herramienta> ObtenerTodas();
    Herramienta? ObtenerPorId(int id);
    Herramienta Agregar(Herramienta h);
    bool Actualizar(Herramienta h);
    bool Eliminar(int id);
}

/// <summary>Repositorio en memoria (seguro para hilos). Se puede cambiar por SQL Server sin tocar las otras capas.</summary>
public class HerramientaRepository : IHerramientaRepository
{
    private readonly List<Herramienta> _datos = new();
    private readonly object _lock = new();
    private int _siguienteId = 1;

    public HerramientaRepository()
    {
        // Datos iniciales de ejemplo
        Agregar(new() { Nombre = "Martillo",     Marca = "Stanley", Tipo = "Carpintero", Precio = 15.50m });
        Agregar(new() { Nombre = "Martillo",     Marca = "Stanley", Tipo = "Demolición", Precio = 28.00m });
        Agregar(new() { Nombre = "Martillo",     Marca = "Truper",  Tipo = "Carpintero", Precio = 9.75m });
        Agregar(new() { Nombre = "Martillo",     Marca = "Truper",  Tipo = "Goma",       Precio = 8.25m });
        Agregar(new() { Nombre = "Destornillador", Marca = "Stanley", Tipo = "Plano",    Precio = 4.50m });
        Agregar(new() { Nombre = "Destornillador", Marca = "Stanley", Tipo = "Estrella", Precio = 4.75m });
        Agregar(new() { Nombre = "Destornillador", Marca = "Bosch",   Tipo = "Eléctrico", Precio = 39.99m });
        Agregar(new() { Nombre = "Taladro",      Marca = "Bosch",   Tipo = "Inalámbrico", Precio = 129.00m });
        Agregar(new() { Nombre = "Taladro",      Marca = "Bosch",   Tipo = "Percutor",    Precio = 99.90m });
        Agregar(new() { Nombre = "Taladro",      Marca = "DeWalt",  Tipo = "Inalámbrico", Precio = 159.00m });
        Agregar(new() { Nombre = "Sierra",       Marca = "DeWalt",  Tipo = "Circular",    Precio = 119.00m });
        Agregar(new() { Nombre = "Sierra",       Marca = "Truper",  Tipo = "Manual",      Precio = 12.00m });
    }

    public IEnumerable<Herramienta> ObtenerTodas()
    {
        lock (_lock) return _datos.Select(Clonar).ToList();
    }

    public Herramienta? ObtenerPorId(int id)
    {
        lock (_lock)
        {
            var h = _datos.FirstOrDefault(x => x.Id == id);
            return h is null ? null : Clonar(h);
        }
    }

    public Herramienta Agregar(Herramienta h)
    {
        lock (_lock)
        {
            h.Id = _siguienteId++;
            _datos.Add(Clonar(h));
            return h;
        }
    }

    public bool Actualizar(Herramienta h)
    {
        lock (_lock)
        {
            var existente = _datos.FirstOrDefault(x => x.Id == h.Id);
            if (existente is null) return false;
            existente.Nombre = h.Nombre;
            existente.Marca = h.Marca;
            existente.Tipo = h.Tipo;
            existente.Precio = h.Precio;
            return true;
        }
    }

    public bool Eliminar(int id)
    {
        lock (_lock) return _datos.RemoveAll(x => x.Id == id) > 0;
    }

    private static Herramienta Clonar(Herramienta h) => new()
    {
        Id = h.Id, Nombre = h.Nombre, Marca = h.Marca, Tipo = h.Tipo, Precio = h.Precio
    };
}
