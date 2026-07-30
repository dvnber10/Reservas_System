using System;
using System.Collections.Generic;

namespace ReservasFondoXYZ.Data.Entities;

public partial class Temporada
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public bool EsAlta { get; set; }

    public bool? EsEspecial { get; set; }

    public string? DiasSemanaAplica { get; set; }

    public virtual ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();
}
