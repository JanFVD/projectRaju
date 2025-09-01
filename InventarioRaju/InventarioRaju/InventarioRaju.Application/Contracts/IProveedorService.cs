
using InventarioRaju.Application.DTOs.ProveedoresDTO;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Contracts
{
    public interface IProveedorService
    {
        Task<IEnumerable<ProveedorDTO>> GetAll(bool status);
        Task<Proveedor> GetById(int id);
        Task<int> Insert(ProveedorDTO proveedorDTO);
        Task<int> Update(ProveedorDTO proveedorDTO);
        Task<int> Delete(int id);

        Task<IEnumerable<ProveedorDTO>> SearchByName(string name);
        Task<IEnumerable<ProveedorSimpleDTO>> GetSimpleList();
    }
}
