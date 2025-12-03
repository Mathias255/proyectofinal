using Microsoft.EntityFrameworkCore;
using proyectofinal.Entities;

namespace proyectofinal.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Empleados> Empleados { get; set; }
        public DbSet<Carros> Carros { get; set; }
        public DbSet<Ventas> Ventas { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<Servicio> Servicios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ------------------------------
            // CLIENTES
            // ------------------------------
            modelBuilder.Entity<Clientes>(tb =>
            {
                tb.HasKey(col => col.IdCliente);
                tb.Property(col => col.IdCliente).UseIdentityColumn().ValueGeneratedOnAdd();

                tb.Property(col => col.Nombre).HasMaxLength(200);
                tb.Property(col => col.Apellido).HasMaxLength(200);
                tb.Property(col => col.DNI).HasMaxLength(20);
                tb.Property(col => col.Telefono).HasMaxLength(20);

                tb.ToTable("Clientes");
            });

            // ------------------------------
            // EMPLEADOS
            // ------------------------------
            modelBuilder.Entity<Empleados>(tb =>
            {
                tb.HasKey(col => col.IdEmpleado);
                tb.Property(col => col.IdEmpleado).UseIdentityColumn().ValueGeneratedOnAdd();

                tb.Property(col => col.Nombre).HasMaxLength(200);
                tb.Property(col => col.Apellido).HasMaxLength(200);

                tb.ToTable("Empleados");
            });

            // ------------------------------
            // CARROS (Vehículos)
            // ------------------------------
            modelBuilder.Entity<Carros>(tb =>
            {
                tb.HasKey(col => col.IdVehiculo);
                tb.Property(col => col.IdVehiculo).UseIdentityColumn().ValueGeneratedOnAdd();

                tb.Property(col => col.Marca).HasMaxLength(100);
                tb.Property(col => col.Modelo).HasMaxLength(100);
                tb.Property(col => col.Color).HasMaxLength(50);
                tb.Property(col => col.VIN).HasMaxLength(100);

                tb.ToTable("Carros");
            });

            // ------------------------------
            // PROVEEDORES
            // ------------------------------
            modelBuilder.Entity<Proveedor>(tb =>
            {
                tb.HasKey(col => col.IdProveedor);
                tb.Property(col => col.IdProveedor).UseIdentityColumn().ValueGeneratedOnAdd();

                tb.Property(col => col.Nombre).HasMaxLength(200);
                tb.Property(col => col.Telefono).HasMaxLength(20);
                tb.Property(col => col.Email).HasMaxLength(100);

                tb.ToTable("Proveedores");
            });

            // ------------------------------
            // COMPRAS
            // ------------------------------
            modelBuilder.Entity<Compra>(tb =>
            {
                tb.HasKey(col => col.IdCompra);
                tb.Property(col => col.IdCompra).UseIdentityColumn().ValueGeneratedOnAdd();

                tb.Property(col => col.PrecioCompra).HasColumnType("decimal(12,2)");

                // Proveedor (1 - N)
                tb.HasOne(col => col.Proveedor)
                  .WithMany(col => col.Compras)
                  .HasForeignKey(col => col.IdProveedor);

                // Vehículo (1 - N)
                tb.HasOne(col => col.Vehiculo)
                  .WithMany(col => col.Compras)
                  .HasForeignKey(col => col.IdVehiculo);

                tb.ToTable("Compras");
            });

            // ------------------------------
            // SERVICIO
            // ------------------------------
            modelBuilder.Entity<Servicio>(tb =>
            {
                tb.HasKey(col => col.IdServicio);
                tb.Property(col => col.IdServicio).UseIdentityColumn().ValueGeneratedOnAdd();

                tb.Property(col => col.Descripcion).HasMaxLength(300);
                tb.Property(col => col.Costo).HasColumnType("decimal(10,2)");

                tb.HasOne(col => col.Vehiculo)
                  .WithMany(col => col.Servicios)
                  .HasForeignKey(col => col.IdVehiculo);

                tb.ToTable("Servicios");
            });

            // ------------------------------
            // VENTAS
            // ------------------------------
            modelBuilder.Entity<Ventas>(tb =>
            {
                tb.HasKey(col => col.IdVenta);
                tb.Property(col => col.IdVenta).UseIdentityColumn().ValueGeneratedOnAdd();

                tb.Property(col => col.PrecioVenta).HasColumnType("decimal(12,2)");

                // Cliente (1 - N)
                tb.HasOne(col => col.Cliente)
                  .WithMany(col => col.Ventas)
                  .HasForeignKey(col => col.IdCliente);

                // Vehículo (1 - N)
                tb.HasOne(col => col.Vehiculo)
                  .WithMany(col => col.Ventas)
                  .HasForeignKey(col => col.IdVehiculo);

                // Empleado (1 - N)
                tb.HasOne(col => col.Empleado)
                  .WithMany(col => col.Ventas)
                  .HasForeignKey(col => col.IdEmpleado);

                tb.ToTable("Ventas");
            });
        }
    }
}
