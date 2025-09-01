using InventarioRaju.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioRaju.Domain.Contracts
{
    public interface ICategoriaRepository
    {

        Task<IEnumerable<Categoria>> GetAll(bool status);
        Task<Categoria> GetById(int id);
        Task<int> Insert(Categoria categoria);
        Task<int> Update(Categoria categoria);
        Task<int> Delete(int id);

        Task<IEnumerable<Categoria>> SearchByName(string name);
        Task<IEnumerable<Categoria>> GetSimpleList();


    }
}
