using HerramientasVentas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace HerramientasVentas.Data

{    // ===================== CAPA DE DATOS =====================

    public partial class HerramientasVentasDbContext : DbContext
    {
        public HerramientasVentasDbContext(DbContextOptions<HerramientasVentasDbContext> options)
        : base(options)
        {
        }
        public virtual DbSet<Herramienta> Herramientas { get; set; }

        public virtual DbSet<InventarioHerramienta> InventarioHerramientas { get; set; }

        public virtual DbSet<Cliente> Clientes { get; set; }

        public virtual DbSet<Marca> Marcas { get; set; }

        public virtual DbSet<Equipo> Equipos { get; set; }

        public virtual DbSet<Maquina> Maquinas { get; set; }

        public virtual DbSet<Alquiler> Alquileres { get; set; }

        public virtual DbSet<OrdenTrabajo> OrdenesTrabajo { get; set; }

        public virtual DbSet<Movimiento> Movimientos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Herramienta>(entity =>
            {
                entity.Property(e => e.Nombre).HasMaxLength(50);
                entity.Property(e => e.Marca).HasMaxLength(50);
                entity.Property(e => e.Tipo).HasMaxLength(50);
                entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            });

            modelBuilder.Entity<InventarioHerramienta>(entity =>
            {
                entity.HasIndex(e => e.IdHerramienta).IsUnique();
                entity.Property(e => e.TotalVendido).HasColumnType("decimal(12,2)");
            });

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.Property(e => e.Nombre).HasMaxLength(100);
                entity.Property(e => e.Telefono).HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Direccion).HasMaxLength(200);
                entity.Property(e => e.FechaRegistro).HasColumnType("DateTime2");

            });

            modelBuilder.Entity<Marca>(entity =>
            {
                entity.Property(e => e.NombreMarca).HasMaxLength(50);

            });

            modelBuilder.Entity<Equipo>(entity =>
            {
                entity.Property(e => e.Marca).HasMaxLength(50);
                entity.Property(e => e.Modelo).HasMaxLength(100);
                entity.Property(e => e.Serie).HasMaxLength(100);

            });

            modelBuilder.Entity<Maquina>(entity =>
            {
                entity.Property(e => e.Codigo).HasMaxLength(20);
                entity.Property(e => e.Nombre).HasMaxLength(100);
                entity.Property(e => e.Marca).HasMaxLength(50);
                entity.Property(e => e.Modelo).HasMaxLength(100);
                entity.Property(e => e.Estado).HasMaxLength(30);
                entity.Property(e => e.PrecioDia).HasColumnType("decimal(10,2)");

            });

            modelBuilder.Entity<Alquiler>(entity =>
            {
                entity.Property(e => e.Codigo).HasMaxLength(20);
                entity.Property(e => e.Cliente).HasMaxLength(100);
                entity.Property(e => e.Maquina).HasMaxLength(150);
                entity.Property(e => e.FechaInicio).HasMaxLength(10);
                entity.Property(e => e.FechaDevolucion).HasMaxLength(10);
                entity.Property(e => e.Estado).HasMaxLength(30);
                entity.Property(e => e.Total).HasColumnType("decimal(10,2)");
            });

            modelBuilder.Entity<OrdenTrabajo>(entity =>
            {
                // NumeroOrden lo calcula SQL Server solo , por eso Entity Framework nunca debe intentar guardarlo
                var numeroOrden = entity.Property(e => e.NumeroOrden).ValueGeneratedOnAddOrUpdate();
                numeroOrden.Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);
                numeroOrden.Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore); 
                entity.HasIndex(e => e.IdCliente, "IX_OrdenesTrabajo_IdCliente");
                entity.Property(e => e.Cliente).HasMaxLength(100);
                entity.HasIndex(e => e.IdMarca, "IX_OrdenesTrabajo_IdMarca");
                entity.Property(e => e.Marca).HasMaxLength(50);
                entity.HasIndex(e => e.IdEquipo, "IX_OrdenesTrabajo_IdEquipo");
                entity.Property(e => e.Modelo).HasMaxLength(100);
                entity.Property(e => e.Serie).HasMaxLength(100);
                entity.Property(e => e.TipoHerramienta).HasMaxLength(50);
                entity.Property(e => e.EstadoRecepcion).HasMaxLength(30);
                entity.Property(e => e.FallasReportadas).HasMaxLength(2000);
                entity.Property(e => e.NotasRecepcion).HasMaxLength(2000);
                entity.Property(e => e.FechaIngreso).HasColumnType("DateTime2");
                entity.Property(e => e.FechaActualizacion).HasColumnType("DateTime2");
                entity.Property(e => e.Estado).HasMaxLength(30);
                entity.Property(e => e.Diagnostico).HasMaxLength(2000);
                entity.Property(e => e.TrabajosRealizados).HasMaxLength(2000);
                entity.Property(e => e.CostoManoObra).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Total).HasColumnType("decimal(10,2)");
                entity.Property(e => e.FechaEntrega).HasColumnType("DateTime2");

            });

            modelBuilder.Entity<Movimiento>(entity =>
            {
                entity.Property(e => e.Tipo).HasMaxLength(30);
                entity.Property(e => e.Referencia).HasMaxLength(20);
                entity.Property(e => e.Descripcion).HasMaxLength(300);
                entity.Property(e => e.Responsable).HasMaxLength(100);
                entity.Property(e => e.Fecha).HasColumnType("DateTime2");

            });

            base.OnModelCreating(modelBuilder);
        }

    }
}
