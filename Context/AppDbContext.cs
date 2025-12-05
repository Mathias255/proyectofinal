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
        public DbSet<ImagenCarro> ImagenesCarro { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ------------------------------
            // CLIENTES
            // ------------------------------
            modelBuilder.Entity<Clientes>(tb =>
            {
                tb.HasKey(col => col.ClienteId);
                tb.Property(col => col.ClienteId).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.Nombre).HasMaxLength(200);
                tb.Property(col => col.Apellido).HasMaxLength(200);
                tb.Property(col => col.Cedula).HasMaxLength(20);
                tb.Property(col => col.Telefono).HasMaxLength(20);
                tb.ToTable("Clientes");
            });

            // ------------------------------
            // EMPLEADOS
            // ------------------------------
            modelBuilder.Entity<Empleados>(tb =>
            {
                tb.HasKey(col => col.EmpleadoId);
                tb.Property(col => col.EmpleadoId).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.Nombre).HasMaxLength(200);
                tb.Property(col => col.Apellido).HasMaxLength(200);
                tb.ToTable("Empleados");
            });

            // ------------------------------
            // CARROS (Vehículos)
            // ------------------------------
            modelBuilder.Entity<Carros>(tb =>
            {
                tb.HasKey(col => col.CarroId);
                tb.Property(col => col.CarroId).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.Marca).HasMaxLength(100);
                tb.Property(col => col.Modelo).HasMaxLength(100);
                tb.Property(col => col.Color).HasMaxLength(50);
                tb.ToTable("Carros");
            });

            // ------------------------------
            // PROVEEDORES
            // ------------------------------
            modelBuilder.Entity<Proveedor>(tb =>
            {
                tb.HasKey(col => col.ProveedorId);
                tb.Property(col => col.ProveedorId).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.NombreEmpresa).HasMaxLength(200);
                tb.Property(col => col.Telefono).HasMaxLength(20);
                tb.Property(col => col.Email).HasMaxLength(100);
                tb.ToTable("Proveedores");
            });

            // ------------------------------
            // COMPRAS
            // ------------------------------
            modelBuilder.Entity<Compra>(tb =>
            {
                tb.HasKey(col => col.CompraId);
                tb.Property(col => col.CompraId).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.MontoTotal).HasColumnType("decimal(12,2)");

                // Proveedor (1 - N) - CORREGIDO: Usamos el objeto de navegación 'Proveedor'
                tb.HasOne(col => col.Proveedor)
                    .WithMany(col => col.Compras)
                    .HasForeignKey(col => col.ProveedorId);

                // Carro (1 - N) - CORREGIDO: Usamos el objeto de navegación 'Carro'
                tb.HasOne(col => col.Carro)
                    .WithMany(col => col.Compras)
                    .HasForeignKey(col => col.CarroId);

                tb.ToTable("Compras");
            });

            // ------------------------------
            // SERVICIO
            // ------------------------------
            modelBuilder.Entity<Servicio>(tb =>
            {
                tb.HasKey(col => col.ServicioId);
                tb.Property(col => col.ServicioId).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.Descripcion).HasMaxLength(300);
                tb.Property(col => col.CostoManoDeObra).HasColumnType("decimal(10,2)");

                // Carro (1 - N) - CORREGIDO: Usamos el objeto de navegación 'Carro'
                tb.HasOne(col => col.Carro)
                    .WithMany(col => col.Servicios)
                    .HasForeignKey(col => col.CarroId);

                tb.ToTable("Servicios");
            });

            // ------------------------------
            // VENTAS
            // ------------------------------
            modelBuilder.Entity<Ventas>(tb =>
            {
                tb.HasKey(col => col.VentaId);
                tb.Property(col => col.VentaId).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.MontoTotal).HasColumnType("decimal(12,2)");

                // Cliente (1 - N) - CORREGIDO: Usamos el objeto de navegación 'Cliente'
                tb.HasOne(col => col.Cliente)
                    .WithMany(col => col.Ventas)
                    .HasForeignKey(col => col.ClienteId);

                // Carro (1 - N) - CORREGIDO: Usamos el objeto de navegación 'Carro'
                tb.HasOne(col => col.Carro)
                    .WithMany(col => col.Ventas)
                    .HasForeignKey(col => col.CarroId);

                // Empleado (1 - N) - CORREGIDO: Usamos el objeto de navegación 'Empleado'
                tb.HasOne(col => col.Empleado)
                    .WithMany(col => col.Ventas)
                    .HasForeignKey(col => col.EmpleadoId);

                tb.ToTable("Ventas");
            });

            // ------------------------------
            // IMAGENES DE CARROS (Nuevo)
            // ------------------------------
            modelBuilder.Entity<ImagenCarro>(tb =>
            {
                tb.HasKey(col => col.ImagenCarroId);
                tb.Property(col => col.ImagenCarroId).UseIdentityColumn().ValueGeneratedOnAdd();
                tb.Property(col => col.UrlImagen).HasMaxLength(500).IsRequired();
                tb.Property(col => col.Descripcion).HasMaxLength(300);

                // Relación (1 - N): Un carro tiene muchas imágenes - CORREGIDO: Usamos el objeto de navegación 'Carro'
                tb.HasOne(col => col.Carro)
                    .WithMany(col => col.Imagenes)
                    .HasForeignKey(col => col.CarroId)
                    .IsRequired();

                tb.ToTable("ImagenesCarro");
            });
        }
    }
}
