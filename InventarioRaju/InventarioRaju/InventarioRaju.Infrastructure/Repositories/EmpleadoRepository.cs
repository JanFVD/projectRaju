using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using InventarioRaju.Infrastructure.Contex;
using Microsoft.EntityFrameworkCore;


namespace InventarioRaju.Infrastructure.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {

        private readonly InventarioRajuContext context;

        public EmpleadoRepository(InventarioRajuContext context)
        {
            this.context = context;
        }
        public async Task<int> Delete(int id)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            var empleado = await context.Empleados.FindAsync(id);

            if (empleado != null)
            {
                context.Empleados.Remove(empleado);
                return await context.SaveChangesAsync();
            }

            return -1;
        }

        public async Task<IEnumerable<Empleado>> GetAll(bool status)
        {
             return await context.Empleados
                .Where(item => item.Status == status).ToListAsync();
        }

        public async Task<Empleado> GetById(int id)
        {
            return await context.Empleados.FindAsync(id);
        }

        public async Task<IEnumerable<Empleado>> GetSimpleList()
        {
            return await context.Empleados
                      .Select(e => new Empleado
                      {
                          Id = e.Id,
                          Nombre = e.Nombre
                      })
                      .Where(k => k.Status == true)
                      .ToListAsync();
        }

        public async Task<int> Insert(Empleado empleado)
        {

            await context.Empleados.AddAsync(empleado);
            int id = await context.SaveChangesAsync();
            return id;
        }

        public async  Task<IEnumerable<Empleado>> SearchByName(string name)
        {

            return await context.Empleados
                        .Where(item => item.Nombre.Contains(name))
                        .ToListAsync();
        }

        public async Task<int> Update(Empleado empleado)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            context.Empleados.Update(empleado);
            int rpta = await context.SaveChangesAsync();
            return rpta;
        }
    }
}
