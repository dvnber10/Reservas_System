using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.DTOs
{
    public class TarifaDto
    {
        public int Id { get; set; }
        public int AlojamientoId { get; set; }
        public string AlojamientoNombre { get; set; } = string.Empty;
        public int TemporadaId { get; set; }
        public string TemporadaNombre { get; set; } = string.Empty;
        public int PersonasDesde { get; set; }
        public int PersonasHasta { get; set; }
        public decimal PrecioPorNoche { get; set; }
        public decimal? PrecioPersonaAdicional { get; set; }
        public string Observaciones { get; set; } = string.Empty;
    }
}