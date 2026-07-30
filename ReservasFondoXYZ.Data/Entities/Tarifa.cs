using System;
using System.Collections.Generic;

namespace ReservasFondoXYZ.Data.Entities;

public partial class Tarifa
{
    public int Id { get; set; }

    public int AlojamientoId { get; set; }

    public int TemporadaId { get; set; }

    public int PersonasDesde { get; set; }

    public int PersonasHasta { get; set; }

    public decimal PrecioPorNoche { get; set; }

    public decimal? PrecioPersonaAdicional { get; set; }

    public string? Observaciones { get; set; }

    public virtual Alojamiento Alojamiento { get; set; } = null!;

    public virtual Temporada Temporada { get; set; } = null!;
}
