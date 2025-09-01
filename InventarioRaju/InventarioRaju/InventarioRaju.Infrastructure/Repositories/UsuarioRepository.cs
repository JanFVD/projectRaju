using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using InventarioRaju.Infrastructure.Contex;
using Microsoft.EntityFrameworkCore;


namespace InventarioRaju.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly InventarioRajuContext context;
        public UsuarioRepository(InventarioRajuContext context)
        {
            this.context = context;
        }
        public async Task<int> Delete(int id)
        {
            // Liberar entidades rastreadas explícitamente
            context.ChangeTracker.Clear();

            var usuario = await context.Usuarios.FindAsync(id);

            if (usuario != null)
            {
                context.Usuarios.Remove(usuario);
                return await context.SaveChangesAsync();
            }

            return -1;
        }

        public async Task<IEnumerable<Usuario>> GetAll(bool status)
        {
            return await context.Usuarios
          .Where(usuario => usuario.Status == status)
          .Include(usuario => usuario.Empleado)
          .Select(usuario => new Usuario
          {
              Id = usuario.Id,
              Nombre = usuario.Nombre,
              Correo = usuario.Correo,
              Contraseña = usuario.Contraseña,
              Rol = usuario.Rol,
              Status = usuario.Status,
              EmpleadoId = usuario.EmpleadoId,
              Empleado = new Empleado
              {
                  Id=usuario.Empleado.Id,
                  Nombre=usuario.Empleado.Nombre,
              }

          })
          .ToListAsync();
        }

        public async Task<Usuario> GetById(int id)
        {
            return await context.Usuarios.FindAsync(id);
        }

        public async Task<IEnumerable<Usuario>> GetSimpleList()
        {
            return await context.Usuarios
                     .Select(u => new Usuario
                     {
                         Id = u.Id,
                         Nombre = u.Nombre,
                     })
                     .Where(k => k.Status == true)
                     .ToListAsync();
        }

        public async Task<int> Insert(Usuario usuario)
        {
            await context.Usuarios.AddAsync(usuario);
            int id = await context.SaveChangesAsync();
            return id;
        }

        public async Task<IEnumerable<Usuario>> SearchByName(string name)
        {
            return await context.Usuarios
                      .Where(item => item.Nombre.Contains(name))
                      .ToListAsync();
        }

        public async Task<int> Update(Usuario usuario)
        {
            context.ChangeTracker.Clear();

            context.Usuarios.Update(usuario);
            int rpta = await context.SaveChangesAsync();
            return rpta;
        }
    }
}
