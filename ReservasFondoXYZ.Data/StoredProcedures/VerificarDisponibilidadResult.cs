using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Data.StoredProcedures
{
    public class VerificarDisponibilidadResult
    {
        public bool Disponible { get; set; }

        public string Estado { get; set; } = string.Empty;

        public DateTime? OcupadaHasta { get; set; }

        public DateTime? FechaReservaInicio { get; set; }

        public DateTime? FechaReservaFin { get; set; }
    }
}