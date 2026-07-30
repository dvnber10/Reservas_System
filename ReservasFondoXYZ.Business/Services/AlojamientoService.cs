using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReservasFondoXYZ.Common.DTOs;
using ReservasFondoXYZ.Data.Repositories;

namespace ReservasFondoXYZ.Common.Services
{
    // se creo el crud completo por si proximamente se pide el uso de roles como administrador que pueda crear o editar el alojamiento.
    public class AlojamientoService
    {
        private readonly AlojamientoRepository _alojamientoRepository;

        public AlojamientoService(AlojamientoRepository alojamientoRepository)
        {
            _alojamientoRepository = alojamientoRepository;
        }

        /// Obtener todos los alojamientos
        public async Task<List<AlojamientoDto>> ObtenerTodosAsync()
        {
            var alojamientos = await _alojamientoRepository.GetAllAsync();
            return alojamientos.Select(a => new AlojamientoDto
            {
                Id = a.Id,
                SedeId = a.SedeId,
                SedeNombre = a.Sede?.Nombre ?? "",
                Nombre = a.Nombre,
                CapacidadMaxima = a.CapacidadMaxima,
                NumeroHabitaciones = a.NumeroHabitaciones,
                Descripcion = a.Descripcion!,
                TieneCocina = a.TieneCocina,
                TieneTV = a.TieneTV,
                TieneBañoPrivado = a.TieneBañoPrivado
            }).ToList();
        }

        // Obtener alojamientos por sede
        public async Task<List<AlojamientoDto>> ObtenerPorSedeAsync(int sedeId)
        {
            var alojamientos = await _alojamientoRepository.GetBySedeIdAsync(sedeId);
            return alojamientos.Select(a => new AlojamientoDto
            {
                Id = a.Id,
                SedeId = a.SedeId,
                SedeNombre = a.Sede?.Nombre ?? "",
                Nombre = a.Nombre,
                CapacidadMaxima = a.CapacidadMaxima,
                NumeroHabitaciones = a.NumeroHabitaciones,
                Descripcion = a.Descripcion!,
                TieneCocina = a.TieneCocina,
                TieneTV = a.TieneTV!,
                TieneBañoPrivado = a.TieneBañoPrivado!
            }).ToList();
        }

        // Obtener un alojamiento por Id
        public async Task<AlojamientoDto?> ObtenerPorIdAsync(int id)
        {
            var a = await _alojamientoRepository.GetByIdAsync(id);
            if (a == null) return null;
            return new AlojamientoDto
            {
                Id = a.Id,
                SedeId = a.SedeId,
                SedeNombre = a.Sede?.Nombre ?? "",
                Nombre = a.Nombre,
                CapacidadMaxima = a.CapacidadMaxima,
                NumeroHabitaciones = a.NumeroHabitaciones,
                Descripcion = a.Descripcion!,
                TieneCocina = a.TieneCocina,
                TieneTV = a.TieneTV,
                TieneBañoPrivado = a.TieneBañoPrivado
            };
        }

        public async Task<List<AlojamientoDto>> ObtenerPorIdsAsync(List<int> ids)
        {
            var alojamientos = await _alojamientoRepository.GetByIdsAsync(ids);
            return alojamientos.Select(a => new AlojamientoDto
            {
                Id = a.Id,
                SedeId = a.SedeId,
                SedeNombre = a.Sede?.Nombre ?? "",
                Nombre = a.Nombre,
                CapacidadMaxima = a.CapacidadMaxima,
                NumeroHabitaciones = a.NumeroHabitaciones,
                Descripcion = a.Descripcion!,
                TieneCocina = a.TieneCocina,
                TieneTV = a.TieneTV,
                TieneBañoPrivado = a.TieneBañoPrivado
            }).ToList();
        }

        // Crear nuevo alojamiento
        public async Task<AlojamientoDto> CrearAsync(AlojamientoDto dto)
        {
            var alojamiento = new Data.Entities.Alojamiento
            {
                SedeId = dto.SedeId,
                Nombre = dto.Nombre,
                CapacidadMaxima = dto.CapacidadMaxima,
                NumeroHabitaciones = dto.NumeroHabitaciones,
                Descripcion = dto.Descripcion,
                TieneCocina = dto.TieneCocina,
                TieneTV = dto.TieneTV,
                TieneBañoPrivado = dto.TieneBañoPrivado
            };
            var creado = await _alojamientoRepository.CreateAsync(alojamiento);
            dto.Id = creado.Id;
            return dto;
        }

        // Actualizar alojamiento
        public async Task<bool> ActualizarAsync(AlojamientoDto dto)
        {
            var a = await _alojamientoRepository.GetByIdAsync(dto.Id);
            if (a == null) return false;
            a.SedeId = dto.SedeId;
            a.Nombre = dto.Nombre;
            a.CapacidadMaxima = dto.CapacidadMaxima;
            a.NumeroHabitaciones = dto.NumeroHabitaciones;
            a.Descripcion = dto.Descripcion;
            a.TieneCocina = dto.TieneCocina;
            a.TieneTV = dto.TieneTV;
            a.TieneBañoPrivado = dto.TieneBañoPrivado;
            return await _alojamientoRepository.UpdateAsync(a);
        }

        // Eliminar alojamiento
        public async Task<bool> EliminarAsync(int id)
        {
            return await _alojamientoRepository.DeleteAsync(id);
        }
    }
}