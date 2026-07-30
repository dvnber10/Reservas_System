using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace ReservasFondoXYZ.Data.Entities
{
    public class ApplicationUser: IdentityUser
    {
        public string NumeroDocumento { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Celular { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string Municipio { get; set; } = string.Empty;
        public string Barrio { get; set; } = string.Empty;
        public string DireccionResidencia { get; set; } = string.Empty;
        public string TelefonoResidencia { get; set; } = string.Empty;
        public string PreguntaSecreta { get; set; } = string.Empty;
        public string RespuestaSecreta { get; set; } = string.Empty;
        public bool AutorizaEmail { get; set; }
        public bool AutorizaCelular { get; set; }
    }
}