using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReservasFondoXYZ.Common.DTOs;
using ReservasFondoXYZ.Data.Repositories;

namespace ReservasFondoXYZ.Common.Services
{
    public class SedeService
    {
        // al igual que todos los servicios y repositorios se penso a futuro en el manejo de roles.
        private readonly SedeRepository _sedeRepository;

        public SedeService(SedeRepository sedeRepository)
        {
            _sedeRepository = sedeRepository;
        }
        // metodo para obtener todas las sedes se recomienda a futuro realizar paginado para estabilidad de carga.
        public async Task<List<SedeDto>> ObtenerTodasAsync()
        {
            var sedes = await _sedeRepository.ObtenerSedesAsync();
            return sedes.Select(s => new SedeDto
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Ciudad = s.Ciudad,
                Tipo = s.Tipo!,
                Descripcion = s.Descripcion!,
                Direccion = s.Direccion!
            }).ToList();
        }
        // se obtiene la sede por ID
        public async Task<SedeDto?> ObtenerPorIdAsync(int id)
        {
            var sede = await _sedeRepository.ObtenerSedePorIdAsync(id);
            if (sede == null) return null;
            return new SedeDto
            {
                Id = sede.Id,
                Nombre = sede.Nombre,
                Ciudad = sede.Ciudad,
                Tipo = sede.Tipo!,
                Descripcion = sede.Descripcion!,
                Direccion = sede.Direccion!
            };
        }
        // creacion de nuevas sedes.
        public async Task<SedeDto> CrearAsync(SedeDto dto)
        {
            var sede = new Data.Entities.Sede
            {
                Nombre = dto.Nombre,
                Ciudad = dto.Ciudad,
                Tipo = dto.Tipo,
                Descripcion = dto.Descripcion,
                Direccion = dto.Direccion
            };
            var creada = await _sedeRepository.CrearSedeAsync(sede);
            dto.Id = creada.Id;
            return dto;
        }
        //  actualizar la sede.
        public async Task<bool> ActualizarAsync(SedeDto dto)
        {
            var sede = await _sedeRepository.ObtenerSedePorIdAsync(dto.Id);
            if (sede == null) return false;
            sede.Nombre = dto.Nombre;
            sede.Ciudad = dto.Ciudad;
            sede.Tipo = dto.Tipo;
            sede.Descripcion = dto.Descripcion;
            sede.Direccion = dto.Direccion;
            return await _sedeRepository.Update(sede);
        }
        // eliminar una sede.
        public async Task<bool> EliminarAsync(int id)
        {
            return await _sedeRepository.DeleteAsync(id);
        }
    }
}
