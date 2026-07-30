using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.DTOs
{
    public class AlojamientoDto
    {
        public int Id { get; set; }
        public int SedeId { get; set; }
        public string SedeNombre { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int CapacidadMaxima { get; set; }
        public int NumeroHabitaciones { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public bool? TieneCocina { get; set; }
        public bool? TieneTV { get; set; }
        public bool? TieneBañoPrivado { get; set; }
    }
}