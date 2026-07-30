using System;
using System.Collections.Generic;

namespace ReservasFondoXYZ.Data.Entities;

public partial class Sede
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Ciudad { get; set; } = null!;

    public string? Tipo { get; set; }

    public string? Descripcion { get; set; }

    public string? Direccion { get; set; }

    public decimal? Latitud { get; set; }

    public decimal? Longitud { get; set; }

    public virtual ICollection<Alojamiento> Alojamientos { get; set; } = new List<Alojamiento>();
}
