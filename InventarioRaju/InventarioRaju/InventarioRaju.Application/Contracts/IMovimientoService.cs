
using InventarioRaju.Application.DTOs.MovimientosDTO;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Contracts
{
    public interface IMovimientoService
    {

        Task<IEnumerable<MovimientoDTO>> GetAll();
        Task<Movimiento> GetById(int id);
        Task<int> Insert(MovimientoDTO movimientoDTO);
        Task<int> Update(MovimientoDTO movimientoDTO);
        Task<int> Delete(int id);

        Task<IEnumerable<MovimientoDTO>> SearchByName(string name);
        Task<IEnumerable<MovimientoSimpleDTO>> GetSimpleList();
    }
}
