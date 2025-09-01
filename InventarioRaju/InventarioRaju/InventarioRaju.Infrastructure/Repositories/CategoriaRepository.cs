using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using InventarioRaju.Infrastructure.Contex;
using Microsoft.EntityFrameworkCore;


namespace InventarioRaju.Infrastructure.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {

        private readonly InventarioRajuContext context;

        public CategoriaRepository(InventarioRajuContext context)
        {
            this.context = context;
        }

        public async Task<int> Delete(int id)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            var categoria = await context.Categorias.FindAsync(id);

            if (categoria != null)
            {
                context.Categorias.Remove(categoria);
                return await context.SaveChangesAsync();
            }

            return -1;
        }

      

        public async Task<IEnumerable<Categoria>> GetAll(bool status)
        {
            return await context.Categorias
               .Where(item => item.Status == status).ToListAsync();
        }

        public async Task<Categoria> GetById(int id)
        {
            return await context.Categorias.FindAsync(id);
        }

        public async Task<IEnumerable<Categoria>> GetSimpleList()
        {
            return await context.Categorias
                     .Select(c => new Categoria
                     {
                         Id = c.Id,
                         Nombre = c.Nombre
                     })
                     .Where(k => k.Status == true)
                     .ToListAsync();
        }

        public async  Task<int> Insert(Categoria categoria)
        {
            await context.Categorias.AddAsync(categoria);
            int id = await context.SaveChangesAsync();
            return id;
        }

        public async Task<IEnumerable<Categoria>> SearchByName(string name)
        {
            return await context.Categorias
                       .Where(item => item.Nombre.Contains(name))
                       .ToListAsync();
        }

        public async Task<int> Update(Categoria categoria)
        {
            context.ChangeTracker.Clear();

            context.Categorias.Update(categoria);
            int rpta = await context.SaveChangesAsync();
            return rpta;
        }
    }
}
