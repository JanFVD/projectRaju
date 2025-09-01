
using InventarioRaju.Application.DTOs.ProductosDTO;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Contracts
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoDTO>> GetAll(bool status);
        Task<Producto> GetById(int id);
        Task<int> Insert(ProductoDTO productoDTO);
        Task<int> Update(ProductoDTO productoDTO);
        Task<int> Delete(int id);

        Task<IEnumerable<ProductoDTO>> SearchByName(string name);
        Task<IEnumerable<ProductoSimpleDTO>> GetSimpleList();

    }
}
