using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using InventarioRaju.Infrastructure.Contex;
using Microsoft.EntityFrameworkCore;


namespace InventarioRaju.Infrastructure.Repositories
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly InventarioRajuContext context;
        public ProveedorRepository(InventarioRajuContext context)
        {
            this.context = context;
        }
        public async Task<int> Delete(int id)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            var proveedor = await context.Proveedores.FindAsync(id);

            if (proveedor != null)
            {
                context.Proveedores.Remove(proveedor);
                return await context.SaveChangesAsync();
            }

            return -1;
        }

        public async Task<IEnumerable<Proveedor>> GetAll(bool status)
        {
            return await context.Proveedores
               .Where(item => item.Status == status).ToListAsync();
        }

        public async Task<Proveedor> GetById(int id)
        {
            return await context.Proveedores.FindAsync(id);
        }

        public async Task<IEnumerable<Proveedor>> GetSimpleList()
        {
            return await context.Proveedores
                      .Select(p => new Proveedor
                      {
                          Id = p.Id,
                          Nombre= p.Nombre
                      })
                      .Where(k => k.Status == true)
                      .ToListAsync();
        }

        public async Task<int> Insert(Proveedor proveedor)
        {
            await context.Proveedores.AddAsync(proveedor);
            int id = await context.SaveChangesAsync();
            return id;
        }

        public async Task<IEnumerable<Proveedor>> SearchByName(string name)
        {
            return await context.Proveedores
                        .Where(item => item.Nombre.Contains(name))
                        .ToListAsync();
        }

        public async Task<int> Update(Proveedor proveedor)
        {

            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            context.Proveedores.Update(proveedor);
            int rpta = await context.SaveChangesAsync();
            return rpta;
        }
    }
}
