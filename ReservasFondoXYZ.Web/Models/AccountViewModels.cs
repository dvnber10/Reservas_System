using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Web.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El número de documento es obligatorio")]
        [Display(Name = "Nro Documento")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "La clave es obligatoria")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "La clave debe tener 4 dígitos")]
        [RegularExpression("^[0-9]{4}$", ErrorMessage = "Solo números")]
        [DataType(DataType.Password)]
        [Display(Name = "Clave")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Recordarme")]
        public bool RememberMe { get; set; }
    }
    public class RegisterViewModel
    {
        // Documento
        [Required(ErrorMessage = "El número de documento es obligatorio")]
        [Display(Name = "Nro Documento")]
        public string NumeroDocumento { get; set; } = string.Empty;

        // Nombre completo
        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        // Fecha de nacimiento
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        // Celular
        [Required(ErrorMessage = "El número de celular es obligatorio")]
        [Phone(ErrorMessage = "Formato de celular inválido")]
        [Display(Name = "Celular")]
        public string Celular { get; set; } = string.Empty;

        // Email (usado como nombre de usuario)
        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        [Display(Name = "Dirección Email")]
        public string Email { get; set; } = string.Empty;

        // Departamento
        [Required(ErrorMessage = "Debe seleccionar un departamento")]
        [Display(Name = "Departamento")]
        public string Departamento { get; set; } = string.Empty;

        // Municipio
        [Required(ErrorMessage = "Debe seleccionar un municipio")]
        [Display(Name = "Municipio")]
        public string Municipio { get; set; } = string.Empty;

        // Barrio
        [Required(ErrorMessage = "El barrio es obligatorio")]
        [Display(Name = "Barrio")]
        public string Barrio { get; set; } = string.Empty;

        // Dirección residencia
        [Required(ErrorMessage = "La dirección de residencia es obligatoria")]
        [Display(Name = "Dirección Residencia")]
        public string DireccionResidencia { get; set; } = string.Empty;

        // Teléfono residencia (opcional)
        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        [Display(Name = "Teléfono Residencia")]
        public string TelefonoResidencia { get; set; } = string.Empty;

        // Pregunta secreta
        [Required(ErrorMessage = "Debe seleccionar una pregunta secreta")]
        [Display(Name = "Pregunta Secreta")]
        public string PreguntaSecreta { get; set; } = string.Empty;

        // Respuesta secreta
        [Required(ErrorMessage = "La respuesta secreta es obligatoria")]
        [Display(Name = "Respuesta Secreta")]
        public string RespuestaSecreta { get; set; } = string.Empty;

        // Autorizaciones
        [Display(Name = "¿Autoriza el envío de información al correo?")]
        public bool AutorizaEmail { get; set; }

        [Display(Name = "¿Autoriza el envío de información al celular?")]
        public bool AutorizaCelular { get; set; }

        // Contraseña (clave) - exactamente 4 números
        [Required(ErrorMessage = "La clave es obligatoria")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "La clave debe tener exactamente 4 números")]
        [DataType(DataType.Password)]
        [Display(Name = "Clave")]
        public string Password { get; set; } = string.Empty;

        // Confirmación de contraseña
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Clave")]
        [Compare("Password", ErrorMessage = "Las claves no coinciden")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}