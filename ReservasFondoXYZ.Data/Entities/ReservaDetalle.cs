using System;
using System.Collections.Generic;

namespace ReservasFondoXYZ.Data.Entities;

public partial class ReservaDetalle
{
    public int Id { get; set; }

    public int ReservaId { get; set; }

    public int AlojamientoId { get; set; }

    public decimal PrecioPorNoche { get; set; }

    public int NumeroNoches { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Alojamiento Alojamiento { get; set; } = null!;

    public virtual Reserva Reserva { get; set; } = null!;
}
