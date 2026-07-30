using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Data.StoredProcedures
{
    public class TarifaResult
    {
        public decimal PrecioPorNoche { get; set; }
        public decimal? PrecioPersonaAdicional { get; set; }
    }
}