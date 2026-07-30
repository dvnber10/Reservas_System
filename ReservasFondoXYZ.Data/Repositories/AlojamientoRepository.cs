using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReservasFondoXYZ.Data.Entities;

namespace ReservasFondoXYZ.Data.Repositories
{
    public class AlojamientoRepository
    {
         private readonly ReservasContext _context;

        public AlojamientoRepository(ReservasContext context)
        {
            _context = context;
        }

        public async Task<List<Alojamiento>> GetAllAsync()
        {
            return await _context.Alojamientos
                .Include(a => a.Sede)
                .ToListAsync();
        }

        public async Task<List<Alojamiento>> GetBySedeIdAsync(int sedeId)
        {
            return await _context.Alojamientos
                .Include(a => a.Sede)
                .Where(a => a.SedeId == sedeId)
                .ToListAsync();
        }

        public async Task<Alojamiento?> GetByIdAsync(int id)
        {
            return await _context.Alojamientos
                .Include(a => a.Sede)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Alojamiento>> GetByIdsAsync(List<int> ids)
        {
            if (ids == null || !ids.Any()) return new List<Alojamiento>();
            return await _context.Alojamientos
                .Include(a => a.Sede)
                .Where(a => ids.Contains(a.Id))
                .ToListAsync();
        }

        // Crear nuevo alojamiento
        public async Task<Alojamiento> CreateAsync(Alojamiento alojamiento)
        {
            _context.Alojamientos.Add(alojamiento);
            await _context.SaveChangesAsync();
            return alojamiento;
        }

        public async Task<bool> UpdateAsync(Alojamiento alojamiento)
        {
            _context.Entry(alojamiento).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ExistsAsync(alojamiento.Id))
                    return false;
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var alojamiento = await _context.Alojamientos.FindAsync(id);
            if (alojamiento == null)
                return false;

            _context.Alojamientos.Remove(alojamiento);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Alojamientos.AnyAsync(e => e.Id == id);
        }
        public async Task<Alojamiento?> GetByNombreAsync(string nombre)
        {
            return await _context.Alojamientos
                .Include(a => a.Sede)
                .FirstOrDefaultAsync(a => a.Nombre == nombre);
         }    
    }
}