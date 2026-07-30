using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Common.DTOs
{
    public class TemporadaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public bool EsAlta { get; set; }
        public bool? EsEspecial { get; set; }
        public string? DiasSemanaAplica { get; set; }
    }
}