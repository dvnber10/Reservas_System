using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ReservasFondoXYZ.Common.Services;
using ReservasFondoXYZ.Web.Models;

namespace ReservasFondoXYZ.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SedeService _sedeService;

    public HomeController(ILogger<HomeController> logger, SedeService sedeService)
    {
        _logger = logger;
        _sedeService = sedeService;
    }
    /// <summary>
    /// vista inicial, presentacion del producto
    /// </summary>
    /// <returns>vista inicial</returns>
    public async Task<IActionResult> Index()
    {
        var sedes = await _sedeService.ObtenerTodasAsync();
        return View(sedes);
    }
    // politicas de privacidad 
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
