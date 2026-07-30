using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.DTOs
{
    public class SedeDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
    }
}