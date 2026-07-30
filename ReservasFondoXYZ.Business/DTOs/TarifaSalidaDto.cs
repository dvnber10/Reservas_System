using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.DTOs
{
    public class TarifaSalidaDto
    {
        public decimal PrecioPorNoche { get; set; }
        public decimal? PrecioPersonaAdicional { get; set; }
    }
}