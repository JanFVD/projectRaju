using InventarioRaju.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioRaju.Domain.Contracts
{
    public interface IMovimientoRepository
    {
        Task<IEnumerable<Movimiento>> GetAll();
        Task<Movimiento> GetById(int id);
        Task<int> Insert(Movimiento movimiento);
        Task<int> Update(Movimiento movimiento);
        Task<int> Delete(int id);

        Task<IEnumerable<Movimiento>> SearchByName(string name);
        Task<IEnumerable<Movimiento>> GetSimpleList();
    }
}
