using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Data.StoredProcedures
{
    public class CalcularTotalResult
    {
        public decimal Total { get; set; }
        public decimal LavanderiaPrecio { get; set; }
        public int NumeroNoches { get; set; }
    }
}