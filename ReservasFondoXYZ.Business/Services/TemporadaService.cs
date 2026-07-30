using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReservasFondoXYZ.Common.DTOs;
using ReservasFondoXYZ.Data.Repositories;

namespace ReservasFondoXYZ.Common.Services
{
    public class TemporadaService
    {
        private readonly TemporadaRepository _temporadaRepository;

        public TemporadaService(TemporadaRepository temporadaRepository)
        {
            _temporadaRepository = temporadaRepository;
        }

        // Obtener todas las temporadas
        public async Task<List<TemporadaDto>> ObtenerTodasAsync()
        {
            var temporadas = await _temporadaRepository.GetAllAsync();
            return temporadas.Select(t => new TemporadaDto
            {
                Id = t.Id,
                Nombre = t.Nombre,
                FechaInicio = t.FechaInicio,
                FechaFin = t.FechaFin,
                EsAlta = t.EsAlta,
                EsEspecial = t.EsEspecial,
                DiasSemanaAplica = t.DiasSemanaAplica
            }).ToList();
        }

        // Obtener temporada por Id
        public async Task<TemporadaDto?> ObtenerPorIdAsync(int id)
        {
            var t = await _temporadaRepository.GetByIdAsync(id);
            if (t == null) return null;
            return new TemporadaDto
            {
                Id = t.Id,
                Nombre = t.Nombre,
                FechaInicio = t.FechaInicio,
                FechaFin = t.FechaFin,
                EsAlta = t.EsAlta,
                EsEspecial = t.EsEspecial,
                DiasSemanaAplica = t.DiasSemanaAplica
            };
        }

        // Obtener temporada que aplica para una fecha específica
        public async Task<TemporadaDto?> ObtenerPorFechaAsync(DateTime fecha)
        {
            var temporada = await _temporadaRepository.GetByFechaAsync(DateOnly.FromDateTime(fecha));
            if (temporada == null) return null;
            return new TemporadaDto
            {
                Id = temporada.Id,
                Nombre = temporada.Nombre,
                FechaInicio = temporada.FechaInicio,
                FechaFin = temporada.FechaFin,
                EsAlta = temporada.EsAlta,
                EsEspecial = temporada.EsEspecial,
                DiasSemanaAplica = temporada.DiasSemanaAplica
            };
        }

        // Crear nueva temporada
        public async Task<TemporadaDto> CrearAsync(TemporadaDto dto)
        {
            var temporada = new Data.Entities.Temporada
            {
                Nombre = dto.Nombre,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                EsAlta = dto.EsAlta,
                EsEspecial = dto.EsEspecial,
                DiasSemanaAplica = dto.DiasSemanaAplica
            };
            var creada = await _temporadaRepository.CreateAsync(temporada);
            dto.Id = creada.Id;
            return dto;
        }

        // Actualizar temporada
        public async Task<bool> ActualizarAsync(TemporadaDto dto)
        {
            var t = await _temporadaRepository.GetByIdAsync(dto.Id);
            if (t == null) return false;
            t.Nombre = dto.Nombre;
            t.FechaInicio = dto.FechaInicio;
            t.FechaFin = dto.FechaFin;
            t.EsAlta = dto.EsAlta;
            t.EsEspecial = dto.EsEspecial;
            t.DiasSemanaAplica = dto.DiasSemanaAplica;
            return await _temporadaRepository.UpdateAsync(t);
        }

        // Eliminar temporada
        public async Task<bool> EliminarAsync(int id)
        {
            return await _temporadaRepository.DeleteAsync(id);
        }
    }
}