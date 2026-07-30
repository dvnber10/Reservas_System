using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.DTOs
{
    public class ReservaDto
    {
        public int Id { get; set; }
        public DateOnly FechaLlegada { get; set; }
        public DateOnly FechaSalida { get; set; }
        public int NumeroPersonas { get; set; }
        public int NumeroHabitaciones { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaReserva { get; set; }
        public string AlojamientoNombre { get; set; } = string.Empty;
        public string SedeNombre { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
    }
}