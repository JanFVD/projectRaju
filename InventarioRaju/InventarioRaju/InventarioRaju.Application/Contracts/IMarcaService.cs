using InventarioRaju.Application.DTOs.MarcasDTO;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Contracts
{
    public interface IMarcaService
    {
        Task<IEnumerable<MarcaDTO>> GetAll();
        Task<Marca> GetById(int id);
        Task<int> Insert(MarcaDTO marcaDTO);
        Task<int> Update(MarcaDTO marcaDTO);
        Task<int> Delete(int id);

        Task<IEnumerable<MarcaDTO>> SearchByName(string name);
        Task<IEnumerable<MarcaSimpleDTO>> GetSimpleList();

    }
}
