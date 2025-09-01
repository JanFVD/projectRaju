using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.MovimientosDTO;
using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Services
{
    public class MovimientoService : IMovimientoService
    {
        private readonly IMovimientoRepository movimientoRepository;
        
        public MovimientoService(IMovimientoRepository movimientoRepository)
        { 
            this.movimientoRepository = movimientoRepository;
        }
        public async Task<int> Delete(int id)
        {
            int rpta = await movimientoRepository.Delete(id);
            return rpta;
        }

        public async Task<IEnumerable<MovimientoDTO>> GetAll()
        {
            var movimientos = await movimientoRepository.GetAll();
            //Mapeo de datos
            return movimientos.Select(item => new MovimientoDTO
            {
                Id = item.Id,
                Fecha = item.Fecha,
                TipoMovimiento = item.TipoMovimiento,
                UsuarioId = item.UsuarioId,
                Serie=item.Serie,
                ProductoId = item.ProductoId,
                Cantidad=item.Cantidad,
                Precio=item.Precio,

              
            });
        }

        public async Task<Movimiento> GetById(int id)
        {
            var movimiento = await movimientoRepository.GetById(id);
            return movimiento;
        }

        public async Task<IEnumerable<MovimientoSimpleDTO>> GetSimpleList()
        {
            var movimientos = await movimientoRepository.GetSimpleList();

            return movimientos.Select(item => new MovimientoSimpleDTO
            {
                Id = item.Id,
                Fecha = item.Fecha,
            });
        }

        public async Task<int> Insert(MovimientoDTO movimientoDTO)
        {
            var movimiento = new Movimiento
            {
                Fecha = movimientoDTO.Fecha,
                TipoMovimiento= movimientoDTO.TipoMovimiento,
                UsuarioId = movimientoDTO.UsuarioId,
                Serie = movimientoDTO.Serie,
                ProductoId = movimientoDTO.ProductoId,
                Cantidad = movimientoDTO.Cantidad,
                Precio = movimientoDTO.Precio,
            };

            return await movimientoRepository.Insert(movimiento);
        }

        public async Task<IEnumerable<MovimientoDTO>> SearchByName(string name)
        {
            var movimientos = await movimientoRepository.SearchByName(name);

            return movimientos.Select(item => new MovimientoDTO
            {
                Id = item.Id,
                Fecha = item.Fecha,
                TipoMovimiento = item.TipoMovimiento,
                UsuarioId = item.UsuarioId,
                Serie = item.Serie,
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad,
                Precio = item.Precio,
            });
        }

        public async Task<int> Update(MovimientoDTO movimientoDTO)
        {
            var movimiento = new Movimiento
            {
                Id = movimientoDTO.Id,
                Fecha = movimientoDTO.Fecha,
                TipoMovimiento = movimientoDTO.TipoMovimiento,
                UsuarioId = movimientoDTO.UsuarioId,
                Serie = movimientoDTO.Serie,
                ProductoId = movimientoDTO.ProductoId,
                Cantidad = movimientoDTO.Cantidad,
                Precio = movimientoDTO.Precio,
            };

            return await movimientoRepository.Update(movimiento);
        }
    }
}
