using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReservasFondoXYZ.Data.Entities;
using ReservasFondoXYZ.Data.StoredProcedures;

namespace ReservasFondoXYZ.Data.Repositories
{
    public class ReservaRepository
    {
        private readonly ReservasContext _context;

        public ReservaRepository(ReservasContext context)
        {
            _context = context;
        }

        public async Task<List<DisponibilidadResult>> ObtenerDisponibilidadAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            // Llamar al stored procedure para obtener la disponibilidad
            var disponibilidad = await _context.Set<DisponibilidadResult>()
                .FromSqlRaw("EXECUTE dbo.sp_DisponibilidadPorRangoFechas @FechaInicio = {0}, @FechaFin = {1}", fechaInicio, fechaFin)
                .ToListAsync();

            return disponibilidad;
        }
        public async Task<List<DisponibilidadResult>> ObtenerDisponibilidadPorFechayNumPersonas(DateTime fechaInicio, DateTime fechaFin, int numeroPersonas)
        {
            // Llamar al stored procedure para obtener la disponibilidad por fecha y número de personas
            var disponibilidad = await _context.Set<DisponibilidadResult>()
                .FromSqlRaw("EXECUTE dbo.sp_DisponibilidadPorRangoFechasyPersonas @FechaInicio = {0}, @FechaFin = {1}, @NumeroPersonas = {2}", fechaInicio, fechaFin, numeroPersonas)
                .ToListAsync();

            return disponibilidad;
        }

        public async Task<TarifaResult> ObtenerTarifaAsync(int alojamientoId, DateTime fecha, int numeroPersonas)
        {
            var result = await _context.Set<TarifaResult>()
                .FromSqlRaw("EXECUTE dbo.sp_TarifasPorSitioTemporadaPersonasAlojamiento @AlojamientoId = {0}, @Fecha = {1}, @NumeroPersonas = {2}",
                    alojamientoId, fecha, numeroPersonas)
                .ToListAsync();
            if (result.FirstOrDefault() == null || result.Count == 0)
            {
                throw new Exception("No se encontró tarifa para el alojamiento y fecha especificados.");
            }
            else
            {
                return result.FirstOrDefault()!;
            }
        }
        public async Task<VerificarDisponibilidadResult?> VerificarDisponibilidadAsync(int alojamientoId, DateTime fechaInicio, DateTime fechaFin, int numeroPersonas)
        {
            var result = await _context.Set<VerificarDisponibilidadResult>()
                .FromSqlRaw("EXEC dbo.sp_VerificarDisponibilidadAlojamiento {0}, {1}, {2}, {3}",
                    alojamientoId, fechaInicio, fechaFin, numeroPersonas)
                .ToListAsync();
            return result.FirstOrDefault();
        }

        public async Task<CalcularTotalResult> CalcularTotalReservaAsync(int alojamientoId, DateOnly inicio, DateOnly fin, int personas, bool incluyeLavanderia)
        {
            var result = await _context.Set<CalcularTotalResult>()
                .FromSqlRaw("EXECUTE dbo.sp_CalcularTarifaCancelar @AlojamientoId = {0}, @FechaInicio = {1}, @FechaFin = {2}, @NumeroPersonas = {3}, @IncluyeLavanderia = {4}",
                    alojamientoId, inicio, fin, personas, incluyeLavanderia ? 1 : 0)
                .ToListAsync();

            return result.FirstOrDefault()!;

        }

        // Obtener reservas por usuario (con detalles y alojamiento)
        public async Task<List<Reserva>> GetByUsuarioIdAsync(string usuarioId)
        {
            return await _context.Reservas
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Alojamiento)
                    .ThenInclude(rd => rd.Sede)
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        // Obtener una reserva por Id con detalles
        public async Task<Reserva?> GetByIdAsync(int id)
        {
            return await _context.Reservas
                .Include(r => r.ReservaDetalles)
                    .ThenInclude(rd => rd.Alojamiento)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // Crear una nueva reserva (incluye cabecera, detalles y ocupación)
        public async Task<int> CreateReservaAsync(Reserva reserva, List<ReservaDetalle> detalles, List<Ocupacion> ocupaciones)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Guardar cabecera
                _context.Reservas.Add(reserva);
                await _context.SaveChangesAsync();

                // 2. Guardar detalles (asignar ReservaId)
                foreach (var detalle in detalles)
                {
                    detalle.ReservaId = reserva.Id;
                }
                _context.ReservaDetalles.AddRange(detalles);
                await _context.SaveChangesAsync();

                // 3. Guardar ocupaciones (asignar ReservaId)
                foreach (var ocup in ocupaciones)
                {
                    ocup.ReservaId = reserva.Id;
                }
                _context.Ocupacion.AddRange(ocupaciones);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return reserva.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Actualizar estado de una reserva (ej: Confirmada, Cancelada)
        public async Task<bool> ActualizarEstadoAsync(int reservaId, string nuevoEstado)
        {
            var reserva = await _context.Reservas.FindAsync(reservaId);
            if (reserva == null) return false;
            reserva.Estado = nuevoEstado;
            if (nuevoEstado == "Confirmada")
                reserva.FechaConfirmacion = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        // Cancelar reserva (eliminar ocupaciones asociadas)
        public async Task<bool> CancelarReservaAsync(int reservaId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var reserva = await _context.Reservas.FindAsync(reservaId);
                if (reserva == null) return false;

                // Eliminar ocupaciones
                var ocupaciones = _context.Ocupacion.Where(o => o.ReservaId == reservaId);
                _context.Ocupacion.RemoveRange(ocupaciones);

                // Cambiar estado
                reserva.Estado = "Cancelada";
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Verificar si un alojamiento está ocupado en un rango de fechas
        public async Task<bool> EstaOcupadoAsync(int alojamientoId, DateOnly inicio, DateOnly fin)
        {
            return await _context.Ocupacion
            .AnyAsync(o => o.AlojamientoId == alojamientoId && o.Fecha >= inicio && o.Fecha < fin);
        }
    }
}