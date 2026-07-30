using System;
using System.Collections.Generic;

namespace ReservasFondoXYZ.Data.Entities;

public partial class Reserva
{
    public int Id { get; set; }

    public string UsuarioId { get; set; } = null!;

    public DateTime FechaReserva { get; set; }

    public DateOnly FechaLlegada { get; set; }

    public DateOnly FechaSalida { get; set; }

    public int NumeroPersonas { get; set; }

    public int NumeroHabitaciones { get; set; }

    public bool? Lavanderia { get; set; }

    public decimal? LavanderiaPrecio { get; set; }

    public decimal Total { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaConfirmacion { get; set; }

    public virtual ICollection<Ocupacion> Ocupacions { get; set; } = new List<Ocupacion>();

    public virtual ICollection<ReservaDetalle> ReservaDetalles { get; set; } = new List<ReservaDetalle>();

}
