using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.DTOs
{
    public class CalculoTotalDto
    {
        public decimal Total { get; set; }
        public decimal LavanderiaPrecio { get; set; }
        public int NumeroNoches { get; set; }
    }
}