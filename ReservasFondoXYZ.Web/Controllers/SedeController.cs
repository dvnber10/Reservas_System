using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ReservasFondoXYZ.Common.Services;

namespace ReservasFondoXYZ.Web.Controllers
{
    [Route("[controller]/[action]")]
    [Authorize]
    public class SedeController : Controller
    {
        private readonly ILogger<SedeController> _logger;
        private readonly AlojamientoService _alojamientoService;

        public SedeController(ILogger<SedeController> logger, SedeService sedeService, AlojamientoService alojamiento)
        {
            _logger = logger;
            _alojamientoService = alojamiento;
        }
        /// <summary>
        /// obtener la sede por el id pasado desde el front
        /// </summary>
        /// <param name="id"></param>
        /// <returns> vista get sedeId</returns>
        /// <exception cref="Exception"> error al seleccionar sede</exception>
        [HttpGet]
        public async Task<IActionResult> GetSedeId(int id)
        {
            try
            {
                var habitaciones = await _alojamientoService.ObtenerPorSedeAsync(id);
                return View(habitaciones);
            }
            catch (System.Exception)
            {
                throw new Exception("Error al seleccionar la sede");
            }

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [HttpGet("Error")]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}