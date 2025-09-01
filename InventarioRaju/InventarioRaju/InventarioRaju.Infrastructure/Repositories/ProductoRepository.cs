using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using InventarioRaju.Infrastructure.Contex;
using Microsoft.EntityFrameworkCore;


namespace InventarioRaju.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly InventarioRajuContext context;

        public ProductoRepository(InventarioRajuContext context)
        {
            this.context = context;
        }


        public async  Task<int> Delete(int id)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            var producto = await context.Productos.FindAsync(id);

            if (producto != null)
            {
                context.Productos.Remove(producto);
                return await context.SaveChangesAsync();
            }

            return -1;
        }

        public async Task<IEnumerable<Producto>> GetAll(bool status)
        {
            return await context.Productos
        .Where(producto => producto.Status == status)
        .Include(producto => producto.Marca)
        .Include(producto => producto.Categoria)
        .Include(producto => producto.Ubicacion)
        .Include(producto => producto.Proveedor)
        .Select(producto => new Producto
        {
            Id = producto.Id,
            Serie = producto.Serie,
            Nombre = producto.Nombre,
            MarcaId = producto.MarcaId,
            CategoriaId = producto.CategoriaId,
            UbicacionId = producto.UbicacionId,
            Medida = producto.Medida,
            Stock = producto.Stock,
            Status = producto.Status,
            ProveedorId = producto.ProveedorId,
            Marca = new Marca
            {
                Id = producto.Marca.Id,
                Nombre = producto.Marca.Nombre
            },
            Categoria = new Categoria
            {
                Id = producto.Categoria.Id,
                Nombre = producto.Categoria.Nombre
            },
            Ubicacion = new Ubicacion
            {
                Id = producto.Ubicacion.Id,
                Codigo = producto.Ubicacion.Codigo
            },
            Proveedor = new Proveedor
            {
                Id = producto.Proveedor.Id,
                Nombre = producto.Proveedor.Nombre
            }
        })
        .ToListAsync();
        }

        public async Task<Producto> GetById(int id)
        {
            return await context.Productos.FindAsync(id);
        }

        public async Task<IEnumerable<Producto>> GetSimpleList()
        {
            return await context.Productos
                     .Select(p => new Producto
                     {
                         Id = p.Id,
                         Serie = p.Serie,
                     })
                     .Where(k => k.Status == true)
                     .ToListAsync();
        }

        public async Task<int> Insert(Producto producto)
        {
            await context.Productos.AddAsync(producto);
           int id = await context.SaveChangesAsync();
            return id;
        }

        public async Task<IEnumerable<Producto>> SearchByName(string name)
        {
            return await context.Productos
                       .Where(item => item.Serie.Contains(name))
                       .ToListAsync();
        }
        

        public async Task<int> Update(Producto producto)
        {
            context.ChangeTracker.Clear();

            context.Productos.Update(producto);
            int rpta = await context.SaveChangesAsync();
            return rpta;
        }
    }
}
