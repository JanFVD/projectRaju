using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.UsuariosDTO;
using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            this.usuarioRepository = usuarioRepository;
        }

        public async Task<int> Delete(int id)
        {
            int rpta = await usuarioRepository.Delete(id);
            return rpta;
        }

        public async Task<IEnumerable<UsuarioDTO>> GetAll(bool status)
        {
            var usuarios = await usuarioRepository.GetAll(status);

            return usuarios.Select(item => new UsuarioDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                Correo = item.Correo,
                Contraseña = item.Contraseña,
                Rol = item.Rol,
                Status = item.Status,
                EmpleadoId = item.EmpleadoId,


            });
        }

        public async Task<Usuario> GetById(int id)
        {
            var usuario = await usuarioRepository.GetById(id);
            return usuario;
        }

        public async Task<IEnumerable<UsuarioSimpleDTO>> GetSimpleList()
        {
            var usuario = await usuarioRepository.GetSimpleList();

            return usuario.Select(item => new UsuarioSimpleDTO
            {
                Id = item.Id,
                Nombre = item.Nombre
            });
        }

        public async Task<int> Insert(UsuarioDTO usuarioDTO)
        {
            //Mapeo de datos
            var usuario = new Usuario();
            usuario.Nombre = usuarioDTO.Nombre;
            usuario.Correo = usuarioDTO.Correo;
            usuario.Contraseña = usuarioDTO.Contraseña;
            usuario.Rol = usuarioDTO.Rol;
            usuario.Status = usuarioDTO.Status;
            usuario.EmpleadoId = usuarioDTO.EmpleadoId;

            int id = await usuarioRepository.Insert(usuario);
            return id;
        }

        public async Task<IEnumerable<UsuarioDTO>> SearchByName(string name)
        {
            var usuarios = await usuarioRepository.SearchByName(name);

            return usuarios.Select(item => new UsuarioDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                Correo = item.Correo,
                Contraseña = item.Contraseña,
                Rol = item.Rol,
                Status = item.Status,
                EmpleadoId = item.EmpleadoId
            });
        }

        public async Task<int> Update(UsuarioDTO usuarioDTO)
        {
            var usuario = new Usuario();
            usuario.Id = usuarioDTO.Id;
            usuario.Nombre = usuarioDTO.Nombre;
            usuario.Correo = usuarioDTO.Correo;
            usuario.Contraseña = usuarioDTO.Contraseña;
            usuario.Rol = usuarioDTO.Rol;
            usuario.Status = usuarioDTO.Status;
            usuario.EmpleadoId = usuarioDTO.EmpleadoId;

            int id = await usuarioRepository.Insert(usuario);
            return id;
        }
    }
}
