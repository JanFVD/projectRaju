using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using InventarioRaju.Infrastructure.Contex;
using Microsoft.EntityFrameworkCore;


namespace InventarioRaju.Infrastructure.Repositories
{
    public class UbicacionRepository : IUbicacionRepository
    {
        private readonly InventarioRajuContext context;

        public UbicacionRepository(InventarioRajuContext context)
        {
            this.context = context;
        }

        public async Task<int> Delete(int id)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            var ubicacion = await context.Ubicaciones.FindAsync(id);

            if (ubicacion != null)
            {
                context.Ubicaciones.Remove(ubicacion);
                return await context.SaveChangesAsync();
            }

            return -1;
        }

        
        async Task<IEnumerable<Ubicacion>> IUbicacionRepository.GetAll()
        {
            return await context.Ubicaciones.ToListAsync();
        }

        public async  Task<Ubicacion> GetById(int id)
        {
            return await context.Ubicaciones.FindAsync(id);
        }

        public async Task<IEnumerable<Ubicacion>> GetSimpleList()
        {
            return await context.Ubicaciones
                     .Select(u => new Ubicacion
                     {
                         Id = u.Id,
                         Codigo = u.Codigo
                     })
                     .ToListAsync();
        }

        public async  Task<int> Insert(Ubicacion ubicacion)
        {
            await context.Ubicaciones.AddAsync(ubicacion);
            int id = await context.SaveChangesAsync();
            return id;
        }

        public async Task<IEnumerable<Ubicacion>> SearchByName(string name)
        {
            return await context.Ubicaciones
                        .Where(item => item.Codigo.Contains(name))
                        .ToListAsync();
        }

        public async Task<int> Update(Ubicacion ubicacion)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            context.Ubicaciones.Update(ubicacion);
            int rpta = await context.SaveChangesAsync();
            return rpta;
        }
    }
}
