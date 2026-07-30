using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReservasFondoXYZ.Common.DTOs;
using ReservasFondoXYZ.Data.Entities;
using ReservasFondoXYZ.Data.Repositories;
using ReservasFondoXYZ.Data.StoredProcedures;

namespace ReservasFondoXYZ.Common.Services
{
    public class ReservaService
    {
        private readonly ReservaRepository _reservaRepository;
        private readonly AlojamientoRepository _alojamientoRepository;

        public ReservaService(ReservaRepository reservaRepository, AlojamientoRepository alojamientoRepository)
        {
            _reservaRepository = reservaRepository;
            _alojamientoRepository = alojamientoRepository;
        }

        public async Task<VerificarDisponibilidadResult> VerificarDisponibilidadIdAlojamiento(int alojamientoId, DateTime fechaInicio, DateTime fechaFin, int numeroPersonas)
        {
            var resultado = await _reservaRepository.VerificarDisponibilidadAsync(alojamientoId, fechaInicio, fechaFin, numeroPersonas);
            return resultado!;
        }
        // Consultar disponibilidad solo por las fechas.
        public async Task<List<DisponibilidadDto>> ConsultarDisponibilidadAsync(DateTime inicio, DateTime fin)
        {
            var resultados = await _reservaRepository.ObtenerDisponibilidadAsync(inicio, fin);
            return resultados.Select(r => new DisponibilidadDto
            {
                AlojamientoId = r.Id,
                SedeId = r.SedeId,
                SedeNombre = r.SedeNombre,
                NombreAlojamiento = r.Nombre,
                CapacidadMaxima = r.CapacidadMaxima,
                NumeroHabitaciones = r.NumeroHabitaciones,
                Ciudad = r.Ciudad,
                Tipo = r.Tipo
            }).ToList();
        }

        // Consultar disponibilidad con filtro de personas
        public async Task<List<DisponibilidadDto>> ConsultarDisponibilidadAsync(DateTime inicio, DateTime fin, int personas)
        {
            var resultados = await _reservaRepository.ObtenerDisponibilidadPorFechayNumPersonas(inicio, fin, personas);
            return resultados.Select(r => new DisponibilidadDto
            {
                AlojamientoId = r.Id,
                SedeId = r.SedeId,
                SedeNombre = r.SedeNombre,
                NombreAlojamiento = r.Nombre,
                CapacidadMaxima = r.CapacidadMaxima,
                NumeroHabitaciones = r.NumeroHabitaciones,
                Ciudad = r.Ciudad,
                Tipo = r.Tipo
            }).ToList();
        }

        // Obtener tarifa por noche para un alojamiento en una fecha específica
        public async Task<TarifaSalidaDto> ObtenerTarifaPorNocheAsync(int alojamientoId, DateTime fecha, int personas)
        {
            var resultado = await _reservaRepository.ObtenerTarifaAsync(alojamientoId, fecha, personas);
            if (resultado == null) throw new Exception("No se encontró tarifa para el alojamiento y fecha especificados.");
            return new TarifaSalidaDto
            {
                PrecioPorNoche = resultado.PrecioPorNoche,
                PrecioPersonaAdicional = resultado.PrecioPersonaAdicional
            };
        }

        public async Task<List<int>> ObtenerIdsDisponiblesAsync(DateTime inicio, DateTime fin, int? personas = null)
        {
            List<DisponibilidadResult> resultados;
            if (personas.HasValue && personas > 0)
                resultados = await _reservaRepository.ObtenerDisponibilidadPorFechayNumPersonas(inicio, fin, personas.Value);
            else
                resultados = await _reservaRepository.ObtenerDisponibilidadAsync(inicio, fin);

            return resultados.Select(r => r.Id).ToList();
        }

        // Calcular total de una reserva 
        public async Task<CalculoTotalDto> CalcularTotalReservaAsync(int alojamientoId, DateOnly inicio, DateOnly fin, int personas, bool incluyeLavanderia)
        {
            var calculo = await _reservaRepository.CalcularTotalReservaAsync(alojamientoId, inicio, fin, personas, incluyeLavanderia);
            if (calculo == null) throw new Exception("No se pudo calcular el total");
            return new CalculoTotalDto
            {
                Total = calculo.Total,
                LavanderiaPrecio = calculo.LavanderiaPrecio,
                NumeroNoches = calculo.NumeroNoches
            };
        }

        // Crear una reserva (validaciones y persistencia)
        public async Task<int> CrearReservaAsync(string usuarioId, int alojamientoId, DateOnly inicio, DateOnly fin, int personas, int numHabitaciones, bool lavanderia)
        {
            // Validar que el alojamiento existe
            var alojamiento = await _alojamientoRepository.GetByIdAsync(alojamientoId);
            if (alojamiento == null) throw new Exception("Alojamiento no encontrado");

            // Validar capacidad
            if (personas > alojamiento.CapacidadMaxima)
                throw new Exception($"El alojamiento solo admite hasta {alojamiento.CapacidadMaxima} personas");

            // Validar disponibilidad (ocupación) en el rango de fechas
            var estaOcupado = await _reservaRepository.EstaOcupadoAsync(alojamientoId, inicio, fin);
            if (estaOcupado) throw new Exception("El alojamiento no está disponible en las fechas seleccionadas");

            // Calcular el total
            var calculo = await _reservaRepository.CalcularTotalReservaAsync(alojamientoId, inicio, fin, personas, lavanderia);
            if (calculo == null) throw new Exception("Error al calcular el total");

            // Construir la entidad Reserva
            var reserva = new Reserva
            {
                UsuarioId = usuarioId,
                FechaLlegada = inicio,
                FechaSalida = fin,
                NumeroPersonas = personas,
                NumeroHabitaciones = numHabitaciones,
                Lavanderia = lavanderia,
                LavanderiaPrecio = lavanderia ? 18000 : 0,
                Total = calculo.Total,
                Estado = "Pendiente",
                FechaReserva = DateTime.Now
            };

            // Construir el detalle de reserva (asumiendo un solo alojamiento; si se permiten múltiples, se debe ajustar)
            var detalle = new ReservaDetalle
            {
                AlojamientoId = alojamientoId,
                PrecioPorNoche = calculo.Total / calculo.NumeroNoches, // aproximación; idealmente guardar el desglose
                NumeroNoches = calculo.NumeroNoches,
                Subtotal = calculo.Total
            };

            // Construir ocupaciones (una por cada noche)
            var ocupaciones = new List<Ocupacion>();
            for (var date = inicio; date < fin; date = date.AddDays(1))
            {
                ocupaciones.Add(new Ocupacion
                {
                    AlojamientoId = alojamientoId,
                    Fecha = date,
                    ReservaId = 0  // Se asignará en el repositorio
                });
            }

            // Guardar todo mediante el repositorio
            var reservaId = await _reservaRepository.CreateReservaAsync(reserva, new List<ReservaDetalle> { detalle }, ocupaciones);
            return reservaId;
        }

        // Obtener reservas de un usuario
        public async Task<List<ReservaDto>> ObtenerReservasPorUsuarioAsync(string usuarioId)
        {
            var reservas = await _reservaRepository.GetByUsuarioIdAsync(usuarioId);
            return reservas.Select(r => new ReservaDto
            {
                Id = r.Id,
                FechaLlegada = r.FechaLlegada,
                FechaSalida = r.FechaSalida,
                NumeroPersonas = r.NumeroPersonas,
                NumeroHabitaciones = r.NumeroHabitaciones,
                Total = r.Total,
                Estado = r.Estado!,
                FechaReserva = r.FechaReserva,
                AlojamientoNombre = r.ReservaDetalles.FirstOrDefault()?.Alojamiento?.Nombre ?? "",
                SedeNombre = r.ReservaDetalles.FirstOrDefault()?.Alojamiento?.Sede?.Nombre ?? "",
                Ubicacion = r.ReservaDetalles.FirstOrDefault()?.Alojamiento?.Sede?.Ciudad ?? ""
            }).ToList();
        }

        // Cancelar una reserva (si está pendiente)
        public async Task<bool> CancelarReservaAsync(int reservaId, string usuarioId)
        {
            var reserva = await _reservaRepository.GetByIdAsync(reservaId);
            if (reserva == null) return false;
            if (reserva.UsuarioId != usuarioId) throw new UnauthorizedAccessException("No puede cancelar una reserva de otro usuario");
            if (reserva.Estado != "Pendiente") throw new Exception("Solo se pueden cancelar reservas en estado Pendiente");
            return await _reservaRepository.CancelarReservaAsync(reservaId);
        }

        public async Task<bool> PagarReservaAsync(int idReserva)
        {
            var reserva = await _reservaRepository.GetByIdAsync(idReserva);
            if (reserva?.Estado == "Pagado")
            {
                return false;
            }
            // aqui iria la logica de pagos mediante pasarela o comprobantes de pago.
            // cambio de estado de la reserva
            return await _reservaRepository.ActualizarEstadoAsync(idReserva, "Confirmada");
        }
    }
}