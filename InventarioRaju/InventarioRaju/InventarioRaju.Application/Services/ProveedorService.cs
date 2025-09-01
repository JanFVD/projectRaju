using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.ProveedoresDTO;
using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Services
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository proveedorRepository;

        public ProveedorService(IProveedorRepository proveedorRepository)
        {
           this.proveedorRepository = proveedorRepository;
        }

        public async Task<int> Delete(int id)
        {
            int rpta = await proveedorRepository.Delete(id);
            return rpta;
        }
        

        public async Task<IEnumerable<ProveedorDTO>> GetAll(bool status)
        {
            var proveedores = await proveedorRepository.GetAll(status);

            //Mapeo de datos
            return proveedores.Select(item => new ProveedorDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                Telefono = item.Telefono,
                Correo = item.Correo,
                Direccion = item.Direccion,
                Status = item.Status,
            });
        }

        public async Task<Proveedor> GetById(int id)
        {
            var proveedor = await proveedorRepository.GetById(id);
            return proveedor;
        }

        public async Task<IEnumerable<ProveedorSimpleDTO>> GetSimpleList()
        {
            var proveedores = await proveedorRepository.GetSimpleList();

            return proveedores.Select(item => new ProveedorSimpleDTO
            {
                Id = item.Id,
                Nombre = item.Nombre
            });
        }

        public async Task<int> Insert(ProveedorDTO proveedorDTO)
        {
            var proveedor = new Proveedor
            {
                Nombre = proveedorDTO.Nombre,
                Telefono = proveedorDTO.Telefono,
                Correo = proveedorDTO.Correo,
                Direccion = proveedorDTO.Direccion,
                Status = proveedorDTO.Status
            };

            return await proveedorRepository.Insert(proveedor);
        }

        public async Task<IEnumerable<ProveedorDTO>> SearchByName(string name)
        {
            var proveedores = await proveedorRepository.SearchByName(name);

            return proveedores.Select(item => new ProveedorDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                Telefono = item.Telefono,
                Correo = item.Correo,
                Direccion = item.Direccion,
                Status = item.Status
            });
        }

        public async Task<int> Update(ProveedorDTO proveedorDTO)
        {
            var proveedor = new Proveedor
            {
                Id = proveedorDTO.Id,
                Nombre = proveedorDTO.Nombre,
                Telefono = proveedorDTO.Telefono,
                Correo = proveedorDTO.Correo,
                Direccion= proveedorDTO.Direccion,
                Status = proveedorDTO.Status
            };

            return await proveedorRepository.Update(proveedor);
        }
    }
}
