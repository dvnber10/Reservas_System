using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReservasFondoXYZ.Data.Entities;

namespace ReservasFondoXYZ.Data.Repositories
{
    public class TemporadaRepository
    {
        private readonly ReservasContext _context;

        public TemporadaRepository(ReservasContext context)
        {
            _context = context;
        }

        public async Task<List<Temporada>> GetAllAsync()
        {
            return await _context.Temporadas.ToListAsync();
        }

        public async Task<Temporada?> GetByIdAsync(int id)
        {
            return await _context.Temporadas.FindAsync(id);
        }

        public async Task<Temporada?> GetByFechaAsync(DateOnly fecha)
        {
            return await _context.Temporadas
                .Where(t => fecha >= t.FechaInicio && fecha <= t.FechaFin)
                .OrderByDescending(t => t.EsAlta)
                .ThenByDescending(t => t.EsEspecial)
                .FirstOrDefaultAsync();
        }

        // Crear nueva temporada
        public async Task<Temporada> CreateAsync(Temporada temporada)
        {
            _context.Temporadas.Add(temporada);
            await _context.SaveChangesAsync();
            return temporada;
        }

        public async Task<bool> UpdateAsync(Temporada temporada)
        {
            _context.Entry(temporada).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ExistsAsync(temporada.Id))
                    return false;
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var temporada = await _context.Temporadas.FindAsync(id);
            if (temporada == null)
                return false;

            _context.Temporadas.Remove(temporada);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Temporadas.AnyAsync(e => e.Id == id);
        }
    }
}