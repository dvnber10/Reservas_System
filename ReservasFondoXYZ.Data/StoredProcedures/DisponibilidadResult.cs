using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Data.StoredProcedures
{
    public class DisponibilidadResult
    {
        public int Id { get; set; }
        public int SedeId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int CapacidadMaxima { get; set; }
        public int NumeroHabitaciones { get; set; }
        public string SedeNombre { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
    }
}