
using InventarioRaju.Application.DTOs.EmpleadosDTO;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Contracts
{
    public interface IEmpleadoService
    {
        Task<IEnumerable<EmpleadoDTO>> GetAll(bool status);
        Task<Empleado> GetById(int id);
        Task<int> Insert(EmpleadoDTO empleadoDTO);
        Task<int> Update(EmpleadoDTO empleadoDTO);
        Task<int> Delete(int id);

        Task<IEnumerable<EmpleadoDTO>> SearchByName(string name);
        Task<IEnumerable<EmpleadoSimpleDTO>> GetSimpleList();
    }
}
