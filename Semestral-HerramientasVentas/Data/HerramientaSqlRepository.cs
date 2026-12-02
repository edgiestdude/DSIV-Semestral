using HerramientasVentas.Models;
using Microsoft.EntityFrameworkCore;

namespace HerramientasVentas.Data

// ===================== CAPA DE DATOS =====================

{
    /// <summary> Repositorio de herramientas que guarda los datos en SQL Server usando Entity Framework (EF) Core. </summary>

    /// <summary>Implementa la misma interfaz que el repositorio en memoria, por eso los servicios y controladores no necesitan ningún cambio.</summary>
    public class HerramientaSqlRepository : IHerramientaRepository
    {
        // Factory que entrega un DbContext nuevo cada vez que se le pide
        private readonly IDbContextFactory<HerramientasVentasDbContext> _factory;

        // factory llega por inyección de dependencias, se registra en Program.cs
        public HerramientaSqlRepository(IDbContextFactory<HerramientasVentasDbContext> factory)
        {
            _factory = factory;
        }

        /// <summary>Devuelve todas las herramientas de la tabla Herramientas.</summary>
        public IEnumerable<Herramienta> ObtenerTodas()
        {
            using var db = _factory.CreateDbContext();

            return db.Herramientas.AsNoTracking().ToList(); // ToList() ejecuta SELECT en SQL Server.
        }

        /// <summary>Busca una herramienta por Id. Devuelve null si no existe.</summary>
        public Herramienta? ObtenerPorId(int id)
        {
            using var db = _factory.CreateDbContext();

            // FirstOrDefault devuelve null cuando no hay coincidencia
            // El servicio lo convierte en un error 404
            return db.Herramientas.AsNoTracking().FirstOrDefault(h => h.Id == id);
        }

        /// <summary>Inserta una herramienta nueva y devuelve la misma con su Id generado.</summary>
        public Herramienta Agregar(Herramienta h)
        {
            using var db = _factory.CreateDbContext();
            db.Herramientas.Add(h);
            db.SaveChanges(); // ejecuta el INSERT; SQL Server genera el Id y EF lo copia a h.Id
            return h;
        }

        /// <summary>Actualiza una herramienta existente. Devuelve false si no existe.</summary>
        public bool Actualizar(Herramienta h)
        {
            using var db = _factory.CreateDbContext();

            // Se carga la fila real, EF la vigila y detecta qué campos cambian
            var exist = db.Herramientas.FirstOrDefault(x => x.Id == h.Id);
            if (exist is null) return false;

            exist.Nombre = h.Nombre;
            exist.Marca = h.Marca;
            exist.Tipo = h.Tipo;
            exist.Precio = h.Precio;
            db.SaveChanges(); // ejecuta el UPDATE solo con las columnas que cambiaron
            return true;
        }

        /// <summary>Elimina una herramienta por Id. Devuelve false si no existe.</summary>
        public bool Eliminar(int id)
        {
            using var db = _factory.CreateDbContext();
            using var transaction = db.Database.BeginTransaction();

            try
            {
                var herramienta = db.Herramientas
                    .FirstOrDefault(x => x.Id == id);

                if (herramienta == null)
                    return false;

                // 1. Eliminar los registros de inventario asociados.
                var inventarios = db.InventarioHerramientas
                    .Where(i => i.IdHerramienta == id)
                    .ToList();

                db.InventarioHerramientas.RemoveRange(inventarios);
                db.SaveChanges();

                // 2. Eliminar definitivamente la herramienta.
                db.Herramientas.Remove(herramienta);
                db.SaveChanges();

                // 3. Confirmar los cambios.
                transaction.Commit();

                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
