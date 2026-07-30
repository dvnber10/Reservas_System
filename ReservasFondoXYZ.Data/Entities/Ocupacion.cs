using System;
using System.Collections.Generic;

namespace ReservasFondoXYZ.Data.Entities;

public partial class Ocupacion
{
    public int Id { get; set; }

    public int AlojamientoId { get; set; }

    public DateOnly Fecha { get; set; }

    public int ReservaId { get; set; }

    public virtual Alojamiento Alojamiento { get; set; } = null!;

    public virtual Reserva Reserva { get; set; } = null!;
}
