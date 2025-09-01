using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.ProductosDTO;
using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using System.Windows.Markup;


namespace InventarioRaju.Application.Services
{
    public class ProductoService : IProductoService
    {

        private readonly IProductoRepository productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            this.productoRepository = productoRepository;
        }

        public async Task<int> Delete(int id)
        {
            int rpta = await productoRepository.Delete(id);
            return rpta;
        }

        public async Task<IEnumerable<ProductoDTO>> GetAll(bool status)
        {
            var productos = await productoRepository.GetAll(status);

            return productos.Select(item => new ProductoDTO
            {
                Id = item.Id,
                Serie = item.Serie,
                Nombre = item.Nombre,
                MarcaId = item.MarcaId,
                CategoriaId = item.CategoriaId,
                UbicacionId = item.UbicacionId,
                Medida = item.Medida,
                Stock = item.Stock,
                Status = item.Status,
                ProveedorId = item.ProveedorId,
            });
        }

        public async  Task<Producto> GetById(int id)
        {
            var producto = await productoRepository.GetById(id);
            return producto;
        }

        public async Task<IEnumerable<ProductoSimpleDTO>> GetSimpleList()
        {
            var producto = await productoRepository.GetSimpleList();

            return producto.Select(item => new ProductoSimpleDTO
            {
                Id = item.Id,
                Serie = item.Serie
            });
        }

        public async Task<int> Insert(ProductoDTO productoDTO)
        {
            //mapeo de datos
            var producto = new Producto();
            producto.Serie = productoDTO.Serie;
            producto.Nombre = productoDTO.Nombre;
            producto.MarcaId = productoDTO.MarcaId;
            producto.CategoriaId = productoDTO.CategoriaId;
            producto.UbicacionId = productoDTO.UbicacionId;
            producto.Medida = productoDTO.Medida;
            producto.Stock = productoDTO.Stock;
            producto.Status = productoDTO.Status;
            producto.ProveedorId = productoDTO.ProveedorId;

            int id = await productoRepository.Insert(producto);
            return id;
        }

        public Task<IEnumerable<ProductoDTO>> SearchByName(string name)
        {
            throw new NotImplementedException();
        }

        public Task<int> Update(ProductoDTO productoDTO)
        {
            throw new NotImplementedException();
        }
    }
}
