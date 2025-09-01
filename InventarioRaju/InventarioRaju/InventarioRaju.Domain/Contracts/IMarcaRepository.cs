using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Domain.Contracts
{
    public interface IMarcaRepository 
    {
        Task<IEnumerable<Marca>> GetAll();
        Task<Marca> GetById(int id);
        Task<int> Insert(Marca marca);
        Task<int> Update(Marca marca);
        Task<int> Delete(int id);

        Task<IEnumerable<Marca>> SearchByName(string name);
        Task<IEnumerable<Marca>> GetSimpleList();
        
    }
}
