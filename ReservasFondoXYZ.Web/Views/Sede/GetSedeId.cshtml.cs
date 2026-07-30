using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace ReservasFondoXYZ.Web.Views.Sede
{
    public class GetSedeId : PageModel
    {
        private readonly ILogger<GetSedeId> _logger;

        public GetSedeId(ILogger<GetSedeId> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}