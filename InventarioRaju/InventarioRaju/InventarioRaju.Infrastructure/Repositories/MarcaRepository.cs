using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using InventarioRaju.Infrastructure.Contex;
using Microsoft.EntityFrameworkCore;


namespace InventarioRaju.Infrastructure.Repositories
{
    public class MarcaRepository : IMarcaRepository
    {
        private readonly InventarioRajuContext context;

        public MarcaRepository(InventarioRajuContext context)
        {
            this.context = context;
        }

        public async Task<int> Delete(int id)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            var marca = await context.Marcas.FindAsync(id);

            if (marca != null)
            {
                context.Marcas.Remove(marca);
                return await context.SaveChangesAsync();
            }

            return -1;
        }

        async Task<IEnumerable<Marca>> IMarcaRepository.GetAll()
        {
            return await context.Marcas.ToListAsync();
        }



        public async  Task<Marca> GetById(int id)
        {
            return await context.Marcas.FindAsync(id);
        }

        public async Task<IEnumerable<Marca>> GetSimpleList()
        {
            return await context.Marcas
                      .Select(m => new Marca
                      {
                          Id = m.Id,
                          Nombre = m.Nombre
                      })
                      .ToListAsync();
        }

        public async Task<int> Insert(Marca marca)
        {
            await context.Marcas.AddAsync(marca);
            int id = await context.SaveChangesAsync();
            return id;
        }

        public async Task<IEnumerable<Marca>> SearchByName(string name)
        {
            return await context.Marcas
                        .Where(item => item.Nombre.Contains(name))
                        .ToListAsync();
        }

        public async Task<int> Update(Marca marca)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            context.Marcas.Update(marca);
            int rpta = await context.SaveChangesAsync();
            return rpta;
        }

        
    }
}
