using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.CategoriasDTO;
using InventarioRaju.Application.DTOs.EmpleadosDTO;
using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IEmpleadoRepository empleadoRepository;

        public EmpleadoService(IEmpleadoRepository empleadoRepository)
        {
            this.empleadoRepository = empleadoRepository;
        }

        public async Task<int> Delete(int id)
        {
            int rpta = await empleadoRepository.Delete(id);
            return rpta;
        }

        public async Task<IEnumerable<EmpleadoDTO>> GetAll(bool status)
        {
            var empleados = await empleadoRepository.GetAll(status);

            //Mapeo de datos
            return empleados.Select(item => new EmpleadoDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                Apellidos = item.Apellidos,
                Telefono = item.Telefono,
                TipoEmpleado = item.TipoEmpleado,
                FechaInicio = item.FechaInicio,
                FechaSalida = item.FechaSalida,
                Status = item.Status,
            });
        }

        public async Task<Empleado> GetById(int id)
        {
            var empleado = await empleadoRepository.GetById(id);
            return empleado;
        }

        public async Task<IEnumerable<EmpleadoSimpleDTO>> GetSimpleList()
        {
            var empleados = await empleadoRepository.GetSimpleList();

            return empleados.Select(item => new EmpleadoSimpleDTO
            {
                Id = item.Id,
                Nombre = item.Nombre
            });
        }

        public async Task<int> Insert(EmpleadoDTO empleadoDTO)
        {
            var empleado = new Empleado
            {
                Nombre = empleadoDTO.Nombre,
                Apellidos = empleadoDTO.Apellidos,
                Telefono = empleadoDTO.Telefono,    
                TipoEmpleado = empleadoDTO.TipoEmpleado,
                FechaInicio = empleadoDTO.FechaInicio,
                FechaSalida = empleadoDTO.FechaSalida,
                Status = empleadoDTO.Status

            };

            return await empleadoRepository.Insert(empleado);
        }

        public async Task<IEnumerable<EmpleadoDTO>> SearchByName(string name)
        {
            var empleados = await empleadoRepository.SearchByName(name);

            return empleados.Select(item => new EmpleadoDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                Apellidos = item.Apellidos,
                Telefono= item.Telefono,
                TipoEmpleado = item.TipoEmpleado,
                FechaInicio = item.FechaInicio,
                FechaSalida = item.FechaSalida,
                Status = item.Status
            });
        }

        public async Task<int> Update(EmpleadoDTO empleadoDTO)
        {
            var empleado = new Empleado
            {
                Id =empleadoDTO.Id,
                Nombre= empleadoDTO.Nombre,
                Apellidos = empleadoDTO.Apellidos,
                Telefono = empleadoDTO.Telefono,
                TipoEmpleado = empleadoDTO.TipoEmpleado,
                FechaInicio = empleadoDTO .FechaInicio,
                FechaSalida = empleadoDTO .FechaSalida,
                Status = empleadoDTO .Status
            };

            return await empleadoRepository.Update(empleado);
        }
    }
    
}
