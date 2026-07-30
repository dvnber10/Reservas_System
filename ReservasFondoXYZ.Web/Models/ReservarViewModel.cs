using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Web.Models
{
    public class ReservarViewModel
    {
        [Required(ErrorMessage = "No se encontro el alojamiento")]
        public int idAlojamiento { get; set; }

        [Required(ErrorMessage = "Porfavor seleccione un rango de fecha valido")]
        [Display(Name = "Fecha de llegada")]
        public DateTime FechaLlegada { get; set; } 
        [Required(ErrorMessage = "Porfavor seleccione un rango de fecha valido")]
        [Display(Name = "Fecha de Salida")]
        public DateTime FechaSalida { get; set; } 

        public int NumPersonas {get; set;}

        public int NumHabitaciones {get; set;}

        public bool Lavanderia {get; set;}
    }
}