using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReservasFondoXYZ.Data.Entities;

namespace ReservasFondoXYZ.Data.Repositories
{
    public class SedeRepository
    {
        public readonly ReservasContext _context;

        public SedeRepository(ReservasContext context)
        {
            _context = context;
        }

        public async Task<List<Sede>> ObtenerSedesAsync()
        {
            return await _context.Sedes.ToListAsync();
        }
        public async Task<Sede> ObtenerSedePorIdAsync(int id)
        {
            var sede = await _context.Sedes.FindAsync(id);
            if (sede == null)
            {
                throw new Exception("Sede no encontrada.");
            }
            else
            {
                return sede;
            }
        }

        public async Task<bool> Update(Sede sede)
        {
            _context.Entry(sede).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                if (!await ExistsAsync(sede.Id))
                    return false;
                throw;
            }
        }
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var sede = await _context.Sedes.FindAsync(id);
                if (sede == null)
                    return false;

                _context.Sedes.Remove(sede);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                throw new Exception("Error al eliminar la sede. Verifique que no tenga alojamientos asociados.");
            }
        }

        // Verificar existencia
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Sedes.AnyAsync(e => e.Id == id);
        }

        public async Task<Sede> CrearSedeAsync(Sede sede)
        {
            _context.Sedes.Add(sede);
            await _context.SaveChangesAsync();
            return sede;
        }
    }
}