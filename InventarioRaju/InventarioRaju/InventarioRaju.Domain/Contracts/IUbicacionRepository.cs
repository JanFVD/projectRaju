using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Domain.Contracts
{
    public interface IUbicacionRepository
    {
        Task<IEnumerable<Ubicacion>> GetAll();
        Task<Ubicacion> GetById(int id);
        Task<int> Insert(Ubicacion ubicacion);
        Task<int> Update(Ubicacion ubicacion);
        Task<int> Delete(int id);

        Task<IEnumerable<Ubicacion>> SearchByName(string name);
        Task<IEnumerable<Ubicacion>> GetSimpleList();
    }
}
