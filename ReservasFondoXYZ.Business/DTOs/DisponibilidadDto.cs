using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.DTOs
{
    public class DisponibilidadDto
    {
        public int AlojamientoId { get; set; }
        public int SedeId { get; set; }  
        public string SedeNombre { get; set; } = string.Empty;
        public string NombreAlojamiento { get; set; } = string.Empty;
        public int CapacidadMaxima { get; set; }
        public int NumeroHabitaciones { get; set; }
        public string Ciudad { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
    }
}