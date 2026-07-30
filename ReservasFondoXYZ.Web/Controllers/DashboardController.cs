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
    [Route("[controller]")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly SedeService _sedeService;

        public DashboardController(ILogger<DashboardController> logger, SedeService sedeService)
        {
            _logger = logger;
            _sedeService = sedeService;
        }
        /// <summary>
        /// redireccion a el dashboard con todas las sedes.
        /// </summary>
        /// <returns>vista con todas las sedes</returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index()
        {

            var sedes = await _sedeService.ObtenerTodasAsync();
            return View(sedes);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [HttpGet("Error")]
        public IActionResult Error()
        {
            return View("Error!");
        }
        
    }
}