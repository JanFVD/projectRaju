
using InventarioRaju.Application.DTOs.UbicacionesDTO;
using InventarioRaju.Domain.Entities;

namespace InventarioRaju.Application.Contracts
{
    public interface IUbicacionService
    {

        Task<IEnumerable<UbicacionDTO>> GetAll();
        Task<Ubicacion> GetById(int id);
        Task<int> Insert(UbicacionDTO ubicacionDTO);
        Task<int> Update(UbicacionDTO ubicacionDTO);
        Task<int> Delete(int id);

        Task<IEnumerable<UbicacionDTO>> SearchByName(string name);
        Task<IEnumerable<UbicacionSimpleDTO>> GetSimpleList();
    }
}
