using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ReservasFondoXYZ.Common;
using ReservasFondoXYZ.Data.Entities;
using ReservasFondoXYZ.Web.Models;

namespace ReservasFondoXYZ.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AccountController(ILogger<AccountController> logger, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailService emailService)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        /// <summary>
        /// login de session mediante el uso de Identity 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="returnUrl"></param>
        /// <returns> acceso a la plataforma.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                // Buscar usuario por número de documento
                var user = _userManager.Users.FirstOrDefault(u => u.NumeroDocumento == model.NumeroDocumento);
                // Verificar contraseña
                if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
                {
                    await _signInManager.SignInAsync(user, model.RememberMe);

                    return RedirectToLocal(returnUrl!);

                }
                ModelState.AddModelError(string.Empty, "Número de documento o clave incorrectos.");
            }
            return View(model);
        }
        /// <summary>
        /// vista inicial de registro
        /// </summary>
        /// <returns>vista de registro</returns>
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// accion de registro y redireccion al dashboard
        /// </summary>
        /// <param name="model"></param>
        /// <returns>vista dashboard, acceso a el sistema</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    NumeroDocumento = model.NumeroDocumento,
                    NombreCompleto = model.NombreCompleto,
                    FechaNacimiento = model.FechaNacimiento,
                    Celular = model.Celular,
                    Departamento = model.Departamento,
                    Municipio = model.Municipio,
                    Barrio = model.Barrio,
                    DireccionResidencia = model.DireccionResidencia,
                    TelefonoResidencia = model.TelefonoResidencia,
                    PreguntaSecreta = model.PreguntaSecreta,
                    RespuestaSecreta = model.RespuestaSecreta,
                    AutorizaEmail = model.AutorizaEmail,
                    AutorizaCelular = model.AutorizaCelular
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var callbackUrl = Url.Action("Login", "Account", new { userId = user.Id, code = token }, protocol: HttpContext.Request.Scheme);
                    await _emailService.SendEmailAsync(user.Email, "Confirma tu cuenta",
                        $"Para confirmar tu cuenta, haz clic aquí: <a href='{callbackUrl}'>enlace</a>");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Dashboard");
                }
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            // Si hay error, recargar listas
            ViewBag.Departamentos = new List<string> { "Antioquia", "Cundinamarca", "Valle del Cauca", "Santander" };
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
                return View("Error");
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return View("Error");
            var result = await _userManager.ConfirmEmailAsync(user, code);
            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        /// <summary>
        /// cierre de session mediante el uso de Identity
        /// </summary>
        /// <returns> vista inicial.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// desicion de redireccion al home o al dashboard
        /// </summary>
        /// <param name="returnUrl"></param>
        /// <returns>vista a la cual retornar</returns>
        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            else
                return RedirectToAction("Index", "Dashboard");
        }

        /// <summary>
        ///  creacion del pin y envio de correo.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="respuesta"></param>
        /// <returns> mensage de envio al correo.</returns>
        // GET: /Account/ForgotPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                // No revelar si el usuario existe o no, por seguridad
                if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    return View("ForgotPasswordConfirmation");
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = token }, protocol: HttpContext.Request.Scheme);
                await _emailService.SendEmailAsync(model.Email, "Recuperar contraseña - Reservas FondoXYZ",
                    $"Para restablecer tu contraseña, haz clic aquí: <a href='{callbackUrl}'>enlace</a><br /><br />" +
                    "Si no solicitaste el cambio, ignora este mensaje.");
                _logger.LogInformation("Se ha enviado un correo de recuperación a {Email}", model.Email);
                return View("ForgotPasswordConfirmation");
            }
            return View(model);
        }

        // GET: /Account/ResetPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string code = null!)
        {
            if (code == null)
                return BadRequest("Se requiere un token de recuperación.");
            var model = new ResetPasswordViewModel { Code = code };
            return View(model);
        }

        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                // No revelar que el usuario no existe
                return RedirectToAction("ResetPasswordConfirmation");

            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
                return RedirectToAction("ResetPasswordConfirmation");
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        // GET: /Account/ForgotPasswordConfirmation
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // GET: /Account/ResetPasswordConfirmation
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }



    }
}