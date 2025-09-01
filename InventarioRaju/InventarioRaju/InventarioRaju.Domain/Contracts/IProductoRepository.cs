using InventarioRaju.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioRaju.Domain.Contracts
{
    public interface IProductoRepository
    {

        Task<IEnumerable<Producto>> GetAll(bool status);
        Task<Producto> GetById(int id);
        Task<int> Insert(Producto producto);
        Task<int> Update(Producto producto);
        Task<int> Delete(int id);

        Task<IEnumerable<Producto>> SearchByName(string name);
        Task<IEnumerable<Producto>> GetSimpleList();
    }
}
