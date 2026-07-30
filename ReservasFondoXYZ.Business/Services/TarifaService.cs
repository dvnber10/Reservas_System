using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReservasFondoXYZ.Common.DTOs;
using ReservasFondoXYZ.Data.Repositories;

namespace ReservasFondoXYZ.Common.Services
{
    public class TarifaService
    {
        private readonly TarifaRepository _tarifaRepository;
        private readonly AlojamientoRepository _alojamientoRepository;
        private readonly TemporadaRepository _temporadaRepository;

        public TarifaService(TarifaRepository tarifaRepository,
                             AlojamientoRepository alojamientoRepository,
                             TemporadaRepository temporadaRepository)
        {
            _tarifaRepository = tarifaRepository;
            _alojamientoRepository = alojamientoRepository;
            _temporadaRepository = temporadaRepository;
        }

        // Obtener todas las tarifas (con datos de alojamiento y temporada)
        public async Task<List<TarifaDto>> ObtenerTodasAsync()
        {
            var tarifas = await _tarifaRepository.GetAllAsync();
            return tarifas.Select(t => new TarifaDto
            {
                Id = t.Id,
                AlojamientoId = t.AlojamientoId,
                AlojamientoNombre = t.Alojamiento?.Nombre ?? "",
                TemporadaId = t.TemporadaId,
                TemporadaNombre = t.Temporada?.Nombre ?? "",
                PersonasDesde = t.PersonasDesde,
                PersonasHasta = t.PersonasHasta,
                PrecioPorNoche = t.PrecioPorNoche,
                PrecioPersonaAdicional = t.PrecioPersonaAdicional,
                Observaciones = t.Observaciones!
            }).ToList();
        }

        // Obtener tarifas por alojamiento
        public async Task<List<TarifaDto>> ObtenerPorAlojamientoAsync(int alojamientoId)
        {
            var tarifas = await _tarifaRepository.GetByAlojamientoIdAsync(alojamientoId);
            return tarifas.Select(t => new TarifaDto
            {
                Id = t.Id,
                AlojamientoId = t.AlojamientoId,
                AlojamientoNombre = t.Alojamiento?.Nombre ?? "",
                TemporadaId = t.TemporadaId,
                TemporadaNombre = t.Temporada?.Nombre ?? "",
                PersonasDesde = t.PersonasDesde,
                PersonasHasta = t.PersonasHasta,
                PrecioPorNoche = t.PrecioPorNoche,
                PrecioPersonaAdicional = t.PrecioPersonaAdicional,
                Observaciones = t.Observaciones!
            }).ToList();
        }

        // Obtener tarifa por Id
        public async Task<TarifaDto?> ObtenerPorIdAsync(int id)
        {
            var t = await _tarifaRepository.GetByIdAsync(id);
            if (t == null) return null;
            return new TarifaDto
            {
                Id = t.Id,
                AlojamientoId = t.AlojamientoId,
                AlojamientoNombre = t.Alojamiento?.Nombre ?? "",
                TemporadaId = t.TemporadaId,
                TemporadaNombre = t.Temporada?.Nombre ?? "",
                PersonasDesde = t.PersonasDesde,
                PersonasHasta = t.PersonasHasta,
                PrecioPorNoche = t.PrecioPorNoche,
                PrecioPersonaAdicional = t.PrecioPersonaAdicional,
                Observaciones = t.Observaciones!
            };
        }

        // Crear nueva tarifa
        public async Task<TarifaDto> CrearAsync(TarifaDto dto)
        {
            // Validar que exista el alojamiento y la temporada (opcional)
            var alojamiento = await _alojamientoRepository.GetByIdAsync(dto.AlojamientoId);
            if (alojamiento == null) throw new Exception("Alojamiento no existe");

            var temporada = await _temporadaRepository.GetByIdAsync(dto.TemporadaId);
            if (temporada == null) throw new Exception("Temporada no existe");

            var tarifa = new Data.Entities.Tarifa
            {
                AlojamientoId = dto.AlojamientoId,
                TemporadaId = dto.TemporadaId,
                PersonasDesde = dto.PersonasDesde,
                PersonasHasta = dto.PersonasHasta,
                PrecioPorNoche = dto.PrecioPorNoche,
                PrecioPersonaAdicional = dto.PrecioPersonaAdicional,
                Observaciones = dto.Observaciones
            };
            var creada = await _tarifaRepository.CreateAsync(tarifa);
            dto.Id = creada.Id;
            return dto;
        }

        // Actualizar tarifa existente
        public async Task<bool> ActualizarAsync(TarifaDto dto)
        {
            var t = await _tarifaRepository.GetByIdAsync(dto.Id);
            if (t == null) return false;

            // Validar alojamiento y temporada si cambian
            if (t.AlojamientoId != dto.AlojamientoId)
            {
                var alojamiento = await _alojamientoRepository.GetByIdAsync(dto.AlojamientoId);
                if (alojamiento == null) throw new Exception("Alojamiento no existe");
            }
            if (t.TemporadaId != dto.TemporadaId )
            {
                var temporada = await _temporadaRepository.GetByIdAsync(dto.TemporadaId);
                if (temporada == null) throw new Exception("Temporada no existe");
            }

            t.AlojamientoId = dto.AlojamientoId;
            t.TemporadaId = dto.TemporadaId;
            t.PersonasDesde = dto.PersonasDesde;
            t.PersonasHasta = dto.PersonasHasta;
            t.PrecioPorNoche = dto.PrecioPorNoche;
            t.PrecioPersonaAdicional = dto.PrecioPersonaAdicional;
            t.Observaciones = dto.Observaciones;

            return await _tarifaRepository.UpdateAsync(t);
        }

        // Eliminar tarifa
        public async Task<bool> EliminarAsync(int id)
        {
            return await _tarifaRepository.DeleteAsync(id);
        }

        // Método auxiliar: obtener la tarifa que aplica para una combinación específica 
        public async Task<TarifaDto?> ObtenerTarifaAplicableAsync(int alojamientoId, int temporadaId, int personas)
        {
            var tarifa = await _tarifaRepository.GetByAlojamientoTemporadaPersonasAsync(alojamientoId, temporadaId, personas);
            if (tarifa == null) return null;
            return new TarifaDto
            {
                Id = tarifa.Id,
                AlojamientoId = tarifa.AlojamientoId,
                TemporadaId = tarifa.TemporadaId,
                PersonasDesde = tarifa.PersonasDesde,
                PersonasHasta = tarifa.PersonasHasta,
                PrecioPorNoche = tarifa.PrecioPorNoche,
                PrecioPersonaAdicional = tarifa.PrecioPersonaAdicional,
                Observaciones = tarifa.Observaciones!
            };
        }
    }
}