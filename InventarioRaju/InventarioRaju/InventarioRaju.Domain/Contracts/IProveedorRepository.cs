using InventarioRaju.Domain.Entities;

namespace InventarioRaju.Domain.Contracts
{
    public interface IProveedorRepository
    {
        Task<IEnumerable<Proveedor>> GetAll(bool status);
        Task<Proveedor> GetById(int id);
        Task<int> Insert(Proveedor proveedor);
        Task<int> Update(Proveedor proveedor);
        Task<int> Delete(int id);

        Task<IEnumerable<Proveedor>> SearchByName(string name);
        Task<IEnumerable<Proveedor>> GetSimpleList();
    }
}
