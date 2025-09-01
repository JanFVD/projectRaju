
using InventarioRaju.Application.DTOs.UsuariosDTO;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Contracts
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDTO>> GetAll(bool status);
        Task<Usuario> GetById(int id);
        Task<int> Insert(UsuarioDTO usuarioDTO);
        Task<int> Update(UsuarioDTO usuarioDTO);
        Task<int> Delete(int id);

        Task<IEnumerable<UsuarioDTO>> SearchByName(string name);
        Task<IEnumerable<UsuarioSimpleDTO>> GetSimpleList();

    }
}
