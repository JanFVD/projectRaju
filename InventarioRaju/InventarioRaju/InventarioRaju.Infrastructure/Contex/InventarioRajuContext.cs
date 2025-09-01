using InventarioRaju.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace InventarioRaju.Infrastructure.Contex
{
    public class InventarioRajuContext : DbContext
    {
        public InventarioRajuContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<Ubicacion> Ubicaciones { get; set; }

        
    }



}
