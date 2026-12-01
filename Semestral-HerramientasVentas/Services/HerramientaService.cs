using HerramientasVentas.Data;
using HerramientasVentas.Dtos;
using HerramientasVentas.Events;
using HerramientasVentas.Exceptions;
using HerramientasVentas.Models;

namespace HerramientasVentas.Services;

// ===================== CAPA DE NEGOCIO =====================

public interface IHerramientaService
{
    // Eventos
    event EventHandler<HerramientaEventArgs>? HerramientaCreada;
    event EventHandler<HerramientaEventArgs>? HerramientaActualizada;
    event EventHandler<HerramientaEventArgs>? HerramientaEliminada;

    IEnumerable<Herramienta> Listar(string? nombre, string? marca);
    IEnumerable<string> ListarNombres();
    IEnumerable<string> ListarMarcas(string nombre);
    Herramienta ObtenerPorId(int id);
    Herramienta Crear(HerramientaDto dto);
    Herramienta Actualizar(int id, HerramientaDto dto);
    void Eliminar(int id);
}

public class HerramientaService : IHerramientaService
{
    private readonly IHerramientaRepository _repo;

    public event EventHandler<HerramientaEventArgs>? HerramientaCreada;
    public event EventHandler<HerramientaEventArgs>? HerramientaActualizada;
    public event EventHandler<HerramientaEventArgs>? HerramientaEliminada;

    public HerramientaService(IHerramientaRepository repo) => _repo = repo;

    public IEnumerable<Herramienta> Listar(string? nombre, string? marca)
    {
        var q = _repo.ObtenerTodas();
        if (!string.IsNullOrWhiteSpace(nombre))
            q = q.Where(h => h.Nombre.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(marca))
            q = q.Where(h => h.Marca.Equals(marca.Trim(), StringComparison.OrdinalIgnoreCase));
        return q.OrderBy(h => h.Nombre).ThenBy(h => h.Marca).ThenBy(h => h.Precio).ToList();
    }

    public IEnumerable<string> ListarNombres() =>
        _repo.ObtenerTodas().Select(h => h.Nombre).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(n => n).ToList();

    public IEnumerable<string> ListarMarcas(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ValidacionException("Debe indicar el nombre de la herramienta.");

        return _repo.ObtenerTodas()
            .Where(h => h.Nombre.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(h => h.Marca).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(m => m).ToList();
    }

    public Herramienta ObtenerPorId(int id) =>
        _repo.ObtenerPorId(id) ?? throw new NoEncontradoException($"No existe la herramienta con Id {id}.");

    public Herramienta Crear(HerramientaDto dto)
    {
        Validar(dto);
        VerificarDuplicado(dto, null);

        var nueva = _repo.Agregar(Mapear(dto));
        HerramientaCreada?.Invoke(this, new HerramientaEventArgs(nueva, "CREADA"));
        return nueva;
    }

    public Herramienta Actualizar(int id, HerramientaDto dto)
    {
        Validar(dto);
        ObtenerPorId(id); // lanza 404 si no existe
        VerificarDuplicado(dto, id);

        var h = Mapear(dto);
        h.Id = id;
        _repo.Actualizar(h);
        HerramientaActualizada?.Invoke(this, new HerramientaEventArgs(h, "ACTUALIZADA"));
        return h;
    }

    public void Eliminar(int id)
    {
        var h = ObtenerPorId(id);
        _repo.Eliminar(id);
        HerramientaEliminada?.Invoke(this, new HerramientaEventArgs(h, "ELIMINADA"));
    }

    // ---------- Reglas de negocio ----------
    private static void Validar(HerramientaDto dto)
    {
        if (dto is null) throw new ValidacionException("Los datos son obligatorios.");
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Marca) || string.IsNullOrWhiteSpace(dto.Tipo))
            throw new ValidacionException("Nombre, marca y tipo no pueden estar vacíos.");
        if (dto.Precio <= 0)
            throw new ValidacionException("El precio debe ser mayor que 0.");
    }

    private void VerificarDuplicado(HerramientaDto dto, int? idActual)
    {
        bool existe = _repo.ObtenerTodas().Any(h =>
            h.Id != idActual &&
            h.Nombre.Equals(dto.Nombre.Trim(), StringComparison.OrdinalIgnoreCase) &&
            h.Marca.Equals(dto.Marca.Trim(), StringComparison.OrdinalIgnoreCase) &&
            h.Tipo.Equals(dto.Tipo.Trim(), StringComparison.OrdinalIgnoreCase));

        if (existe)
            throw new ConflictoException("Ya existe esa herramienta con la misma marca y tipo.");
    }

    private static Herramienta Mapear(HerramientaDto dto) => new()
    {
        Nombre = dto.Nombre.Trim(),
        Marca = dto.Marca.Trim(),
        Tipo = dto.Tipo.Trim(),
        Precio = decimal.Round(dto.Precio, 2)
    };
}
