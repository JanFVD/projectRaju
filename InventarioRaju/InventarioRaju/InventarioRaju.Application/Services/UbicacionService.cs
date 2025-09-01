using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.UbicacionesDTO;
using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Services
{
    public class UbicacionService : IUbicacionService
    {
       
        private readonly IUbicacionRepository ubicacionRepository;

        public UbicacionService(IUbicacionRepository ubicacionRepository)
        {
            this.ubicacionRepository = ubicacionRepository;
        }

        public async Task<int> Delete(int id)
        {
            int rpta = await ubicacionRepository.Delete(id);
            return rpta;
        }

        public async Task<IEnumerable<UbicacionDTO>> GetAll()
        {
            var ubicaciones = await ubicacionRepository.GetAll();

            //Mapeo de datos
            return ubicaciones.Select(item => new UbicacionDTO
            {
                Id = item.Id,
                Codigo = item.Codigo,
                NombreUbicacion=item.NombreUbicacion,
            });
        }

        public async Task<Ubicacion> GetById(int id)
        {
            var ubicacion = await ubicacionRepository.GetById(id);
            return ubicacion;
        }

        public async Task<IEnumerable<UbicacionSimpleDTO>> GetSimpleList()
        {

            var ubicaciones = await ubicacionRepository.GetSimpleList();

            return ubicaciones.Select(item => new UbicacionSimpleDTO
            {
                Id = item.Id,
               Codigo=item.Codigo,
            });

        }

        public async Task<int> Insert(UbicacionDTO ubicacionDTO)
        {
            var ubicacion = new Ubicacion
            {
                Codigo = ubicacionDTO.Codigo,
                NombreUbicacion =ubicacionDTO.NombreUbicacion
            };

            return await ubicacionRepository.Insert(ubicacion);
        }

        public async Task<IEnumerable<UbicacionDTO>> SearchByName(string name)
        {
            var ubicaciones = await ubicacionRepository.SearchByName(name);

            return ubicaciones.Select(item => new UbicacionDTO
            {
                Id = item.Id,
                Codigo = item.Codigo,
                NombreUbicacion = item.NombreUbicacion
            });
        }

        public async Task<int> Update(UbicacionDTO ubicacionDTO)
        {
            var ubicacion = new Ubicacion
            {
                Id = ubicacionDTO.Id,
                Codigo = ubicacionDTO.Codigo,
                NombreUbicacion = ubicacionDTO.NombreUbicacion,
                
            };

            return await ubicacionRepository.Update(ubicacion);
        }
    }
}
