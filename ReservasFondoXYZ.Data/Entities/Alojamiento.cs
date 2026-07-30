using System;
using System.Collections.Generic;

namespace ReservasFondoXYZ.Data.Entities;

public partial class Alojamiento
{
    public int Id { get; set; }

    public int SedeId { get; set; }

    public string Nombre { get; set; } = null!;

    public int CapacidadMaxima { get; set; }

    public int NumeroHabitaciones { get; set; }

    public string? Descripcion { get; set; }

    public bool? TieneCocina { get; set; }

    public bool? TieneTV { get; set; }

    public bool? TieneBañoPrivado { get; set; }

    public virtual ICollection<Ocupacion> Ocupacions { get; set; } = new List<Ocupacion>();

    public virtual ICollection<ReservaDetalle> ReservaDetalles { get; set; } = new List<ReservaDetalle>();

    public virtual Sede Sede { get; set; } = null!;

    public virtual ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();
}
