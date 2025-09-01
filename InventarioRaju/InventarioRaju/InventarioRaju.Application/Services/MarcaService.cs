using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.CategoriasDTO;
using InventarioRaju.Application.DTOs.MarcasDTO;
using InventarioRaju.Domain.Contracts;
using InventarioRaju.Domain.Entities;
using System;


namespace InventarioRaju.Application.Services
{
    public class MarcaService : IMarcaService
    {
        private readonly IMarcaRepository marcaRepository;

        public MarcaService(IMarcaRepository marcaRepository)
        {
            this.marcaRepository = marcaRepository;
        }

        public async Task<int> Delete(int id)
        {
            int rpta = await marcaRepository.Delete(id);
            return rpta;
        }

        public async Task<IEnumerable<MarcaDTO>> GetAll()
        {
            var marcas = await marcaRepository.GetAll();


            //Mapeo de datos
            return marcas.Select(item => new MarcaDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                
            }).ToList();
        }

        public async Task<Marca> GetById(int id)
        {
            var marca = await marcaRepository.GetById(id);
            return marca;
        }

        public async Task<IEnumerable<MarcaSimpleDTO>> GetSimpleList()
        {
            var marcas = await marcaRepository.GetSimpleList();

            return marcas.Select(item => new MarcaSimpleDTO
            {
                Id = item.Id,
                Nombre= item.Nombre
            });
        }

        public async Task<int> Insert(MarcaDTO marcaDTO)
        {
            var marca = new Marca
            {
                Nombre = marcaDTO.Nombre,
               
            };

            return await marcaRepository.Insert(marca);
        }

        public async Task<IEnumerable<MarcaDTO>> SearchByName(string name)
        {
            var marcas = await marcaRepository.SearchByName(name);

            return marcas.Select(item => new MarcaDTO
            {
                Id = item.Id,
                Nombre = item.Nombre,
                
            });
        }

        public async Task<int> Update(MarcaDTO marcaDTO)
        {
            var marca = new Marca
            {
                Id = marcaDTO.Id,
                Nombre = marcaDTO.Nombre,
                
            };

            return await marcaRepository.Update(marca);
        }
    }
}
