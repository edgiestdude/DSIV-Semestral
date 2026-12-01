using HerramientasVentas.Data;
using HerramientasVentas.Dtos;
using HerramientasVentas.Exceptions;
using HerramientasVentas.Models;

namespace HerramientasVentas.Services;

// ===================== CAPA DE NEGOCIO =====================

public interface IReparacionService
{
    IEnumerable<Cliente> ListarClientes();
    IEnumerable<Marca> ListarMarcas();
    IEnumerable<Equipo> ListarEquipos();
    IEnumerable<Maquina> ListarMaquinas();
    IEnumerable<Alquiler> ListarAlquileres();
    IEnumerable<OrdenTrabajo> Listar();
    IEnumerable<Movimiento> Historial();
    OrdenTrabajo Obtener(int id);
    OrdenTrabajo Crear(CrearOrdenDto dto);
    OrdenTrabajo Actualizar(int id, ActualizarOrdenDto dto);
}

public class ReparacionService : IReparacionService
{
    private readonly IReparacionRepository _repo;

    public ReparacionService(IReparacionRepository repo)
    {
        _repo = repo;
    }

    // ---------- Consultas ----------
    public IEnumerable<Cliente> ListarClientes() => _repo.ObtenerClientes();
    public IEnumerable<Marca> ListarMarcas() => _repo.ObtenerMarcas();
    public IEnumerable<Equipo> ListarEquipos() => _repo.ObtenerEquipos();
    public IEnumerable<Maquina> ListarMaquinas() => _repo.ObtenerMaquinas();
    public IEnumerable<Alquiler> ListarAlquileres() => _repo.ObtenerAlquileres();
    public IEnumerable<OrdenTrabajo> Listar() => _repo.ObtenerTodas();
    public IEnumerable<Movimiento> Historial() => _repo.ObtenerHistorial();

    public OrdenTrabajo Obtener(int id)
    {
        return _repo.ObtenerPorId(id)
            ?? throw new NoEncontradoException("Orden no encontrada");
    }

    // ---------- Operaciones de órdenes ----------
    public OrdenTrabajo Crear(CrearOrdenDto dto)
    {
        var cliente = _repo.ObtenerClientes().FirstOrDefault(c => c.Id == dto.IdCliente)
            ?? throw new ValidacionException("Cliente inválido");
        var marca = _repo.ObtenerMarcas().FirstOrDefault(m => m.Id == dto.IdMarca)
            ?? throw new ValidacionException("Marca inválida");

        Validar(dto, marca);
        return _repo.Agregar(Mapear(dto, cliente, marca));
    }

    public OrdenTrabajo Actualizar(int id, ActualizarOrdenDto dto)
    {
        // El repositorio mantiene la operación completa bajo un lock.
        return _repo.Actualizar(id, orden => PrepararActualizacion(orden, dto))
            ?? throw new NoEncontradoException("Orden no encontrada");
    }

    private static OrdenTrabajo PrepararActualizacion(OrdenTrabajo orden, ActualizarOrdenDto dto)
    {
        ValidarActualizacion(orden, dto);
        return MapearActualizacion(orden, dto);
    }

    // ---------- Reglas de negocio ----------
    private void Validar(CrearOrdenDto dto, Marca marca)
    {
        if (dto.IdEquipo.HasValue && !_repo.ObtenerEquipos().Any(e =>
            e.Id == dto.IdEquipo && e.Marca == marca.NombreMarca))
            throw new ValidacionException("Equipo o marca inválidos");

        if (string.IsNullOrWhiteSpace(dto.Modelo) || string.IsNullOrWhiteSpace(dto.FallasReportadas))
            throw new ValidacionException("Modelo y fallas requeridos");

        string[] tipos = { "Amoladora angular", "Taladro", "Rotormartillo",
            "Sierra", "Pulidora", "Esmeril", "Otro", "Llave de impacto", "Compresor", "Generador", "Soldadora" };
        string[] estados = { "Por revisar", "Con daños visibles", "Sin encendido", "Desarmado parcial", "Completo" };

        if (!tipos.Contains(dto.TipoHerramienta) || !estados.Contains(dto.EstadoRecepcion))
            throw new ValidacionException("Tipo o estado de recepción inválido");
    }

    private static void ValidarActualizacion(OrdenTrabajo orden, ActualizarOrdenDto dto)
    {
        string[] estados = { "Pendiente", "En Diagnóstico", "En Reparación", "Listo", "Entregado", "Cancelado" };
        if (!estados.Contains(dto.Estado))
            throw new ValidacionException("Estado inválido");
        if (orden.Estado is "Entregado" or "Cancelado")
            throw new ConflictoException("Orden cerrada");
        if (!dto.CostoManoObra.HasValue)
            throw new ValidacionException("Costo requerido");
    }

    // ---------- Conversión de DTO a entidad ----------
    private static OrdenTrabajo Mapear(CrearOrdenDto dto, Cliente cliente, Marca marca)
    {
        var ahora = DateTime.UtcNow;
        return new OrdenTrabajo
        {
            IdCliente = cliente.Id,
            Cliente = cliente.Nombre,
            IdMarca = marca.Id,
            Marca = marca.NombreMarca,
            IdEquipo = dto.IdEquipo,
            Modelo = dto.Modelo.Trim(),
            Serie = dto.Serie.Trim(),
            TipoHerramienta = dto.TipoHerramienta,
            EstadoRecepcion = dto.EstadoRecepcion,
            FallasReportadas = dto.FallasReportadas.Trim(),
            NotasRecepcion = dto.NotasRecepcion.Trim(),
            FechaIngreso = ahora,
            FechaActualizacion = ahora,
            Estado = "Pendiente"
        };
    }

    private static OrdenTrabajo MapearActualizacion(OrdenTrabajo orden, ActualizarOrdenDto dto)
    {
        var costo = decimal.Round(dto.CostoManoObra!.Value, 2);
        var ahora = DateTime.UtcNow;
        orden.Diagnostico = dto.Diagnostico.Trim();
        orden.TrabajosRealizados = dto.TrabajosRealizados.Trim();
        orden.CostoManoObra = costo;
        orden.Total = costo;
        orden.Estado = dto.Estado;
        orden.FechaActualizacion = ahora;
        orden.FechaEntrega = dto.Estado == "Entregado" ? ahora : null;
        return orden;
    }
}
