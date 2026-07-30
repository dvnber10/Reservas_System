using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReservasFondoXYZ.Data.Entities;

namespace ReservasFondoXYZ.Data.Repositories
{
    public class TarifaRepository
    {
        private readonly ReservasContext _context;

        public TarifaRepository(ReservasContext context)
        {
            _context = context;
        }

        public async Task<List<Tarifa>> GetAllAsync()
        {
            return await _context.Tarifas.ToListAsync();
        }

        public async Task<Tarifa?> GetByIdAsync(int id)
        {
            return await _context.Tarifas.FindAsync(id);
        }
        
        public async Task<List<Tarifa>> GetByAlojamientoIdAsync(int alojamientoId)
        {
            return await _context.Tarifas
                .Include(t => t.Temporada)
                .Where(t => t.AlojamientoId == alojamientoId)
                .ToListAsync();
        }

        // Obtener tarifa por alojamiento, temporada y rango de personas
        public async Task<Tarifa?> GetByAlojamientoTemporadaPersonasAsync(int alojamientoId, int temporadaId, int personas)
        {
            return await _context.Tarifas
                .Where(t => t.AlojamientoId == alojamientoId
                         && t.TemporadaId == temporadaId
                         && personas >= t.PersonasDesde
                         && personas <= t.PersonasHasta)
                .OrderByDescending(t => t.PersonasDesde)
                .FirstOrDefaultAsync();
        }

        // Crear nueva tarifa
        public async Task<Tarifa> CreateAsync(Tarifa tarifa)
        {
            _context.Tarifas.Add(tarifa);
            await _context.SaveChangesAsync();
            return tarifa;
        }

        // Actualizar tarifa existente
        public async Task<bool> UpdateAsync(Tarifa tarifa)
        {
            _context.Entry(tarifa).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ExistsAsync(tarifa.Id))
                    return false;
                throw;
            }
        }

        // Eliminar tarifa
        public async Task<bool> DeleteAsync(int id)
        {
            var tarifa = await _context.Tarifas.FindAsync(id);
            if (tarifa == null)
                return false;

            _context.Tarifas.Remove(tarifa);
            await _context.SaveChangesAsync();
            return true;
        }

        // Verificar existencia
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Tarifas.AnyAsync(e => e.Id == id);
        }
    }
}