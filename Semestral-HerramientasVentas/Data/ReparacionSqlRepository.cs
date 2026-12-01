using HerramientasVentas.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace HerramientasVentas.Data

// ===================== CAPA DE DATOS =====================

{
    /// <summary>Repositorio de reparación que guarda los datos en SQL Server usando EF Core.</summary>
    public class ReparacionSqlRepository : IReparacionRepository
    {
        private readonly IDbContextFactory<HerramientasVentasDbContext> _factory;

        public ReparacionSqlRepository(IDbContextFactory<HerramientasVentasDbContext> factory)
        {
            _factory = factory;
        }

        public IEnumerable<Cliente> ObtenerClientes()
        {
            using var db = _factory.CreateDbContext();

            return db.Clientes.AsNoTracking().OrderBy(c => c.Id).ToList();// AsNoTracking y ordenar por Id. ToList() ejecuta SELECT en SQL Server.
        }

        public IEnumerable<Marca> ObtenerMarcas()
        {
            using var db = _factory.CreateDbContext();

            return db.Marcas.AsNoTracking().OrderBy(m => m.Id).ToList();
        }

        public IEnumerable<Equipo> ObtenerEquipos()
        {
            using var db = _factory.CreateDbContext();

            return db.Equipos.AsNoTracking().OrderBy(e => e.Id).ToList();
        }

        public IEnumerable<Maquina> ObtenerMaquinas()
        {
            using var db = _factory.CreateDbContext();

            return db.Maquinas.AsNoTracking().OrderBy(m => m.Id).ToList();
        }

        public IEnumerable<Alquiler> ObtenerAlquileres()
        {
            using var db = _factory.CreateDbContext();

            return db.Alquileres.AsNoTracking().OrderBy(a => a.Id).ToList();
        }

        public IEnumerable<OrdenTrabajo> ObtenerTodas()
        {
            using var db = _factory.CreateDbContext();

            return db.OrdenesTrabajo.AsNoTracking().OrderBy(o => o.Id).ToList();
        }

        public IEnumerable<Movimiento> ObtenerHistorial()
        {
            using var db = _factory.CreateDbContext();

            return db.Movimientos.AsNoTracking().OrderBy(m => m.Id).ToList();
        }

        /// <summary>Busca una orden por Id. Devuelve null si no existe (el servicio lo vuelve 404).</summary>
        public OrdenTrabajo? ObtenerPorId(int id)
        {
            using var db = _factory.CreateDbContext();
            return db.OrdenesTrabajo.AsNoTracking().FirstOrDefault(o => o.Id == id);
        }

        /// <summary>
        /// Inserta una orden nueva y registra su movimiento en el historial.
        /// Se hace en dos guardados porque el NumeroOrden (OT-000001) lo calcula SQL Server
        /// a partir del Id, así que solo existe después del primer guardado, y el historial
        /// lo necesita como referencia. La transacción hace que ambos se guarden juntos
        /// o que no se guarde ninguno.
        /// </summary>

        public OrdenTrabajo Agregar(OrdenTrabajo orden)
        {
            using var db = _factory.CreateDbContext();
            using var transaccion = db.Database.BeginTransaction();

            //Guardar la orden
            db.OrdenesTrabajo.Add(orden);
            db.SaveChanges();

            //Con el NumeroOrden ya disponible, guardar el movimiento.
            RegistrarHistorial(db, orden, "Nueva orden");
            db.SaveChanges();

            //Confirmar. Si algo falló antes, al cerrarse el método sin Commit
            // la transacción se deshace y no queda nada a medias.
            transaccion.Commit();
            return orden;
        }

        /// <summary>
        /// Actualiza una orden existente. La función "modificar" la entrega el servicio:
        /// valida y cambia los campos de la orden (si no es válida, lanza una excepción
        /// y no se guarda nada). Devuelve null si la orden no existe.
        /// </summary>
        public OrdenTrabajo? Actualizar(int id, Func<OrdenTrabajo, OrdenTrabajo> modificar)
        {
            using var db = _factory.CreateDbContext();

            // Se carga la fila real: EF la vigila y detecta lo que cambia.
            var orden = db.OrdenesTrabajo.FirstOrDefault(o => o.Id == id);
            if (orden is null) return null;

            var modificada = modificar(orden);
            RegistrarHistorial(db, modificada, "Actualización");

            // Un solo SaveChanges guarda el UPDATE de la orden y el INSERT del movimiento
            db.SaveChanges();
            return modificada;
        }

        /// <summary>
        /// Agrega un movimiento al historial usando el mismo contexto de la operación.
        /// No se asigna Id: lo genera SQL Server. No guarda por sí solo; el que llama
        /// ejecuta SaveChanges.
        /// </summary>
        private static void RegistrarHistorial(HerramientasVentasDbContext db, OrdenTrabajo orden, string tipo)
        {
            db.Movimientos.Add(new Movimiento
            {
                Tipo = tipo,
                Referencia = orden.NumeroOrden,
                Descripcion = $"{orden.Cliente}: {orden.Estado}",
                Responsable = "Sin autenticar (demo)",
                Fecha = DateTime.UtcNow
            });
        }
    }
}
