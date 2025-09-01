using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using InventarioRaju.Infrastructure.Contex;
using Microsoft.EntityFrameworkCore;

namespace InventarioRaju.Infrastructure.Repositories
{
    public class MovimientoRepository : IMovimientoRepository
    {
        private readonly InventarioRajuContext context;

        public MovimientoRepository(InventarioRajuContext context)
        {
            this.context = context;
        }

        public async Task<int> Delete(int id)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            var movimiento = await context.Movimientos.FindAsync(id);

            if (movimiento != null)
            {
                context.Movimientos.Remove(movimiento);
                return await context.SaveChangesAsync();
            }

            return -1;
        }

        public async Task<IEnumerable<Movimiento>> GetAll()
        {
               return await context.Movimientos
              .Include(m => m.Producto)
              .Include(m => m.Usuario)
              .Select(m => new Movimiento
             {
                     Id = m.Id,
                     Fecha = m.Fecha,
                     TipoMovimiento = m.TipoMovimiento,
                     UsuarioId = m.UsuarioId,
                     Serie = m.Serie,
                     ProductoId = m.ProductoId,
                     Cantidad = m.Cantidad,
                     Precio = m.Precio,

                     Producto = new Producto
                     {
                        Id = m.Producto.Id,
                        Nombre = m.Producto.Nombre
                     },
                      Usuario = new Usuario
                      {
                           Id = m.Usuario.Id,
                           Nombre = m.Usuario.Nombre
                      },
                     
                     
              })
              .ToListAsync();





        }

        public async Task<Movimiento> GetById(int id)
        {
            return await context.Movimientos.FindAsync(id);
        }

        public async Task<IEnumerable<Movimiento>> GetSimpleList()
        {
            return await context.Movimientos
                .Where(m => m.Fecha.Year == 2025)
                .Select(m => new Movimiento
                {
                 Id = m.Id,
                 Fecha = m.Fecha,
                })
                 .ToListAsync();
        }


        public async Task<int> Insert(Movimiento movimiento)
        {
            await context.Movimientos.AddAsync(movimiento);
            int id = await context.SaveChangesAsync();
            return id;
        }
        

        public async Task<IEnumerable<Movimiento>> SearchByName(string name)
        {
            return await context.Movimientos
                .Where(item => item.Fecha.ToString().Contains(name))
                .ToListAsync();
        }

        public async Task<int> Update(Movimiento movimiento)
        {
            context.ChangeTracker.Clear();

            context.Movimientos.Update(movimiento);
            int rpta = await context.SaveChangesAsync();
            return rpta;
        }
    }
}
