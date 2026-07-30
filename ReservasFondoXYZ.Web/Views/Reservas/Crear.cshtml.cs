using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace ReservasFondoXYZ.Web.Views.Reservas
{
    public class Reservar : PageModel
    {
        private readonly ILogger<Reservar> _logger;

        public Reservar(ILogger<Reservar> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}