using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Domain.Contracts
{
    public interface IEmpleadoRepository
    {
        Task<IEnumerable<Empleado>> GetAll(bool status);
        Task<Empleado> GetById(int id);
        Task<int> Insert(Empleado empleado);
        Task<int> Update(Empleado empleado);
        Task<int> Delete(int id);

        Task<IEnumerable<Empleado>> SearchByName(string name);
        Task<IEnumerable<Empleado>> GetSimpleList();
    }
}
