using Microsoft.EntityFrameworkCore;
using TIENDA_TEST_ADRI.Models;

namespace TIENDA_TEST_ADRI.Data
{
    public class TiendaDbContext : DbContext
    {
        public TiendaDbContext(DbContextOptions<TiendaDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed: Usuario administrador por defecto
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                Id = 1,
                Nombre = "Administrador",
                Email = "admin@sgt.com",
                Password = BCryptHelper.HashPassword("admin123"),
                Rol = "Admin",
                FechaRegistro = new DateTime(2024, 1, 1)
            });

            // Seed: Productos de ejemplo
            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Laptop HP Pavilion", Descripcion = "Laptop 15.6\" Intel i5 16GB RAM", Precio = 2500000m, Stock = 10, Categoria = "Tecnología", FechaCreacion = new DateTime(2024, 1, 1) },
                new Producto { Id = 2, Nombre = "Mouse Logitech G203", Descripcion = "Mouse gaming con RGB", Precio = 120000m, Stock = 50, Categoria = "Accesorios", FechaCreacion = new DateTime(2024, 1, 1) },
                new Producto { Id = 3, Nombre = "Teclado Mecánico Redragon", Descripcion = "Teclado mecánico switches blue", Precio = 180000m, Stock = 30, Categoria = "Accesorios", FechaCreacion = new DateTime(2024, 1, 1) },
                new Producto { Id = 4, Nombre = "Monitor Samsung 27\"", Descripcion = "Monitor LED Full HD 75Hz", Precio = 950000m, Stock = 15, Categoria = "Tecnología", FechaCreacion = new DateTime(2024, 1, 1) },
                new Producto { Id = 5, Nombre = "Audífonos Sony WH-1000XM5", Descripcion = "Audífonos inalámbricos con cancelación de ruido", Precio = 1500000m, Stock = 8, Categoria = "Audio", FechaCreacion = new DateTime(2024, 1, 1) }
            );
        }
    }

    // Helper simple para hash de contraseñas (sin dependencia externa)
    public static class BCryptHelper
    {
        public static string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hashedPassword;
        }
    }
}
