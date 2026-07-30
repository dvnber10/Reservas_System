using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace ReservasFondoXYZ.Web.Views.Reservas
{
    public class Buscar : PageModel
    {
        private readonly ILogger<Buscar> _logger;

        public Buscar(ILogger<Buscar> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}