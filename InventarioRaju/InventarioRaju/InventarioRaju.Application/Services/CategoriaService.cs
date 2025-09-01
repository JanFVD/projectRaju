using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.CategoriasDTO;
using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;


namespace InventarioRaju.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository categoriaRepository;


        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            this.categoriaRepository = categoriaRepository;
        }


        public async Task<int> Delete(int id)
        {
            int rpta = await categoriaRepository.Delete(id);
            return rpta;
        }

        public async Task<IEnumerable<CategoriaDTO>> GetAll(bool status)
        {
            var categorias = await categoriaRepository.GetAll(status);

            //Mapeo de datos
            return categorias.Select(item => new CategoriaDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                Descripcion = item.Descripcion,
                Status = item.Status,
            });
        }

        public async  Task<Categoria> GetById(int id)
        {
            var categoria = await categoriaRepository.GetById(id);
            return categoria;
        }

        public async Task<IEnumerable<CategoriaSimpleDTO>> GetSimpleList()
        {
            var categorias = await categoriaRepository.GetSimpleList();

            return categorias.Select(item => new CategoriaSimpleDTO
            {
                Id = item.Id,
                Nombre = item.Nombre
            });
        }

        public async Task<int> Insert(CategoriaDTO categoriaDTO)
        {
            var categoria = new Categoria
            {
                Nombre= categoriaDTO.Nombre,
                Descripcion = categoriaDTO.Descripcion,
                Status = categoriaDTO.Status
            };

            return await categoriaRepository.Insert(categoria);
        }

        public async  Task<IEnumerable<CategoriaDTO>> SearchByName(string name)
        {
            var categorias = await categoriaRepository.SearchByName(name);

            return categorias.Select(item => new CategoriaDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                Descripcion = item.Descripcion,
                Status = item.Status
            });
        }

        public async Task<int> Update(CategoriaDTO categoriaDTO)
        {
            var categoria = new Categoria
            {
                Id = categoriaDTO.Id,
                Nombre = categoriaDTO.Nombre,
                Descripcion= categoriaDTO.Descripcion,
                Status = categoriaDTO.Status
            };

            return await categoriaRepository.Update(categoria);
        }
    }
}
