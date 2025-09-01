using InventarioRaju.Application.DTOs.CategoriasDTO;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Contracts
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDTO>> GetAll(bool status);
        Task<Categoria> GetById(int id);
        Task<int> Insert(CategoriaDTO categoriaDTO);
        Task<int> Update(CategoriaDTO categoriaDTO);
        Task<int> Delete(int id);

        Task<IEnumerable<CategoriaDTO>> SearchByName(string name);
        Task<IEnumerable<CategoriaSimpleDTO>> GetSimpleList();

    }
}
