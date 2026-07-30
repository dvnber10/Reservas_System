using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservasFondoXYZ.Common.DTOs;
using ReservasFondoXYZ.Common.Services;
using ReservasFondoXYZ.Web.Models;

namespace ReservasFondoXYZ.Web.Controllers
{
    [Route("[controller]/[action]")]
    [Authorize]
    public class ReservasController : Controller
    {
        private readonly ILogger<ReservasController> _logger;
        private readonly ReservaService _reservaService;
        private readonly SedeService _sedeService;
        private readonly AlojamientoService _alojamientoService;

        public ReservasController(ILogger<ReservasController> logger, ReservaService reservaService, SedeService sedeService, AlojamientoService alojamientoService)
        {
            _logger = logger;
            _reservaService = reservaService;
            _sedeService = sedeService;
            _alojamientoService = alojamientoService;
        }
        /// <summary>
        ///  funcion de busqueda que trae datos segun los filtros iniciales 
        /// </summary>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <param name="personas"></param>
        /// <returns>listado de apartamentos disponibles</returns>
        [HttpGet]
        public async Task<IActionResult> Buscar(DateTime? fechaInicio, DateTime? fechaFin, int? personas, int? sedeId)
        {
            // Valores para el formulario
            ViewBag.FechaInicio = fechaInicio ?? DateTime.Today;
            ViewBag.FechaFin = fechaFin ?? DateTime.Today.AddDays(1);
            ViewBag.Personas = personas ?? 1;
            ViewBag.Sedes = await _sedeService.ObtenerTodasAsync();
            ViewBag.SedeId = sedeId;

            List<AlojamientoDto> alojamientosDisponibles = new List<AlojamientoDto>();

            if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio < fechaFin)
            {
                // 1. Obtener IDs de alojamientos disponibles según fechas y personas
                var idsDisponibles = await _reservaService.ObtenerIdsDisponiblesAsync(fechaInicio.Value, fechaFin.Value, personas);

                // 2. Si se seleccionó una sede, filtrar por ella
                if (sedeId.HasValue && sedeId > 0)
                {
                    // Necesitamos saber la sede de cada alojamiento; podemos obtener primero los DTOs completos y luego filtrar.
                    // O bien, podríamos filtrar por sede en el SP, pero para simplificar, obtendremos los completos y luego filtraremos.
                    var alojamientosCompletos = await _alojamientoService.ObtenerPorIdsAsync(idsDisponibles);
                    alojamientosDisponibles = alojamientosCompletos.Where(a => a.SedeId == sedeId.Value).ToList();
                }
                else
                {
                    alojamientosDisponibles = await _alojamientoService.ObtenerPorIdsAsync(idsDisponibles);
                }
            }
            else
            {
                // Si no hay fechas, podemos mostrar un mensaje o vacío
                alojamientosDisponibles = new List<AlojamientoDto>();
            }

            return View(alojamientosDisponibles);
        }

        /// <summary>
        /// busqueda por sede para buscar en una sola area ejemplo sede villeta.
        /// </summary>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <param name="personas"></param>
        /// <param name="sedeId"></param>
        /// <returns> lista de apartamentos disponibles en una sede especifica</returns>
        [HttpPost]
        public async Task<IActionResult> BuscarBySede(DateTime? fechaInicio, DateTime? fechaFin, int? personas, int? sedeId)
        {
            ViewBag.FechaInicio = fechaInicio ?? DateTime.Today;
            ViewBag.FechaFin = fechaFin ?? DateTime.Today.AddDays(1);
            ViewBag.Personas = personas ?? 1;
            ViewBag.Sedes = await _sedeService.ObtenerTodasAsync();
            ViewBag.SedeId = sedeId;

            if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio < fechaFin)
            {
                List<DisponibilidadDto> disponibles;
                if (personas.HasValue && personas > 0)
                    disponibles = await _reservaService.ConsultarDisponibilidadAsync(fechaInicio.Value, fechaFin.Value, personas.Value);
                else
                    disponibles = await _reservaService.ConsultarDisponibilidadAsync(fechaInicio.Value, fechaFin.Value);

                // Filtrar por sede si se especifica
                if (sedeId.HasValue && sedeId > 0)
                    disponibles = disponibles.Where(d => d.SedeId == sedeId.Value).ToList();

                return View(disponibles);
            }
            return View(new List<DisponibilidadDto>());
        }
        /// <summary>
        /// metodo para buscar si esta disponible un apartamento en un rango de fechas 
        /// </summary>
        /// <param name="idAlojamiento"></param>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <param name="numeroPersonas"></param>
        /// <returns>disponibilidad con datos como disponible hasta una fecha en concreto.</returns>
        [HttpPost]
        public async Task<IActionResult> VerificarDisponibilidadIdAlojamiento(int idAlojamiento, DateTime fechaInicio, DateTime fechaFin, int numeroPersonas)
        {
            try
            {
                var disponibilidad = await _reservaService.VerificarDisponibilidadIdAlojamiento(idAlojamiento, fechaInicio, fechaFin, numeroPersonas);
                return Json(new { success = true, disponibilidad = disponibilidad.Disponible, inicio = disponibilidad.FechaReservaInicio, fin = disponibilidad.FechaReservaFin, ocupada = disponibilidad.OcupadaHasta, estado = disponibilidad.Estado });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, message = ex.Message }); ;
            }
        }

        /// <summary>
        /// metodo para obtener la tarifa de la posible reserva, usado en las ventanas flotantes.
        /// </summary>
        /// <param name="alojamientoId"></param>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <param name="personas"></param>
        /// <param name="lavanderia"></param>
        /// <returns>tarifa calculada mediante el SP</returns>
        [HttpGet]
        public async Task<IActionResult> CalcularTarifa(int alojamientoId, DateTime fechaInicio, DateTime fechaFin, int personas, bool lavanderia = false)
        {
            try
            {
                var total = await _reservaService.CalcularTotalReservaAsync(alojamientoId, DateOnly.FromDateTime(fechaInicio), DateOnly.FromDateTime(fechaFin), personas, lavanderia);
                return Json(new { success = true, total = total.Total, noches = total.NumeroNoches, lavanderiaPrecio = total.LavanderiaPrecio });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// metodo para crear una reserva mediante los datos necesarios como las fechas y la cantidad de personas.
        /// </summary>
        /// <param name="alojamientoId"></param>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <param name="personas"></param>
        /// <param name="numHabitaciones"></param>
        /// <param name="lavanderia"></param>
        /// <returns>vista detalles</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(int alojamientoId, DateTime fechaInicio, DateTime fechaFin, int personas, int numHabitaciones, bool lavanderia)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var reservaId = await _reservaService.CrearReservaAsync(userId, alojamientoId, DateOnly.FromDateTime(fechaInicio), DateOnly.FromDateTime(fechaFin), personas, numHabitaciones, lavanderia);
                TempData["Success"] = "Reserva creada exitosamente.";
                return RedirectToAction("Detalle", new { id = reservaId });
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                TempData["Error"] = ex.Message;
                return RedirectToAction("Buscar", new { fechaInicio, fechaFin, personas });
            }
        }

        /// <summary>
        /// pagina para ver las reservas que tiene un usuario.
        /// </summary>
        /// <returns>vista de reservas</returns>
        [HttpGet]
        public async Task<IActionResult> MisReservas()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reservas = await _reservaService.ObtenerReservasPorUsuarioAsync(userId!);
            return View(reservas);
        }

        /// <summary>
        /// pagina para ver los detalles de una reserva en concreto, solo visualizacion para el usuario.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Detalles de una reserva.</returns>
        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reserva = (await _reservaService.ObtenerReservasPorUsuarioAsync(userId!)).FirstOrDefault(r => r.Id == id);
            if (reserva == null)
                return NotFound();
            return View(reserva);
        }

        /// <summary>
        /// funcion para cancelar una reserva.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>confirmacion o negacion de la cancelacion.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                var result = await _reservaService.CancelarReservaAsync(id, userId!);
                if (result)
                    TempData["Success"] = "Reserva cancelada correctamente.";
                else
                    TempData["Error"] = "No se pudo cancelar la reserva.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("MisReservas");
        }

        /// <summary>
        /// simulacion de pago de una reserva, en los requerimientos no se pide explicitamente que metodos de pago usa
        /// se puede agregar muchos metodos de pago, el mas comun en colombia seria mercado pago, PSE o targeta. 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ir a la vista de las reservas del usuario.</returns>

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PagarReserva(int id)
        {
            try
            {
                var reserva = await _reservaService.PagarReservaAsync(id);
                if (reserva)
                {
                    return RedirectToAction("MisReservas");
                }
                else
                {
                    return Json(new { message = "ocurrio un error en el pago" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { messaje = "Ocurrio un error al procesar la solicitud" + ex });
            }
        }
    }
}