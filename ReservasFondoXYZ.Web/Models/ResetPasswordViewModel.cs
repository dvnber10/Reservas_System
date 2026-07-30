using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ReservasFondoXYZ.Web.Models
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La nueva clave es obligatoria")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "La clave debe tener exactamente 4 números")]
        [RegularExpression("^[0-9]{4}$", ErrorMessage = "La clave debe contener solo números")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva clave")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar nueva clave")]
        [Compare("Password", ErrorMessage = "Las claves no coinciden")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
    }
}