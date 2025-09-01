using InventarioRaju.Domain.Entities;

namespace InventarioRaju.Domain.Contracts
{
    public interface IUsuarioRepository
    {

        Task<IEnumerable<Usuario>> GetAll(bool status);
        Task<Usuario> GetById(int id);
        Task<int> Insert(Usuario usuario);
        Task<int> Update(Usuario usuario);
        Task<int> Delete(int id);

        Task<IEnumerable<Usuario>> SearchByName(string name);
        Task<IEnumerable<Usuario>> GetSimpleList();

    }
}
