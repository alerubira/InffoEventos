using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using InffoEventos.Services.Interfaces;
using InffoEventos.ViewModels;
using System.Security.Claims;
using InffoEventos.Extensions;
using InffoEventos.Constants;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IEmailVerificationService _emailVerificationService;

        public AuthController(IAuthService authService,IEmailVerificationService emailVerificationService)
        {
            _authService = authService;
            _emailVerificationService = emailVerificationService;
        }

        // -----------------------
        // REGISTER
        // -----------------------

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM model)
        {
           
            if (!ModelState.IsValid)
            return View(model);

            var existe =
                await _authService.ValidarEmailDisponible(
                    model.Email);

            if (!existe.Exito)
            {
                ModelState.AddModelError(
                    "",
                    existe.Mensaje!
                );

                return View(model);
            }

            HttpContext.Session.SetObjectAsJson(
                "RegistroPendiente",
                model
            );

            var resultado =
                await _emailVerificationService
                    .GenerarCodigo(model.Email);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(
                    "",
                    resultado.Mensaje!
                );

                return View(model);
            }

            return RedirectToAction(
                nameof(ConfirmarCodigo),
                new { email = model.Email });
        }
     [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReenviarCodigo(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return RedirectToAction(nameof(Register));
        }

        var existe =
            await _authService.ValidarEmailDisponible(email);

        if (!existe.Exito)
        {
            TempData["Error"] = existe.Mensaje;

            return RedirectToAction(
                nameof(ConfirmarCodigo),
                new { email });
        }

        var resultado =
            await _emailVerificationService.GenerarCodigo(email);

        if (!resultado.Exito)
        {
            TempData["Error"] = resultado.Mensaje;

            return RedirectToAction(
                nameof(ConfirmarCodigo),
                new { email });
        }

        TempData["Exito"] = "Se ha enviado un nuevo código de verificación.";

        return RedirectToAction(
            nameof(ConfirmarCodigo),
            new { email });
    }
        [HttpGet]
        public IActionResult ConfirmarCodigo(string email)
        {
             var model = new ConfirmarCodigoVM
            {
                Email = email
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarCodigo(ConfirmarCodigoVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // -----------------------
            // 1. VALIDAR CÓDIGO
            // -----------------------
            var validacion =
                await _emailVerificationService
                    .ValidarCodigo(model.Email, model.Codigo);

            if (!validacion.Exito)
            {
                ModelState.AddModelError("", validacion.Mensaje!);
                return View(model);
            }

            // -----------------------
            // 2. RECUPERAR REGISTERVM DESDE SESSION
            // -----------------------
            var registro =
                HttpContext.Session
                    .GetObjectFromJson<RegisterVM>("RegistroPendiente");

            if (registro == null)
            {
                TempData["Error"] =
                    Constants.MensajesSistema.SesionExpirada;

                 return RedirectToAction(
                        nameof(ConfirmarCodigo),
                        new { model.Email });
            }

            // -----------------------
            // 3. CREAR USUARIO
            // -----------------------
            var resultado =
                await _authService.Registrar(registro);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje!);
                return View(model);
            }

            // -----------------------
            // 4. LIMPIAR SESSION
            // -----------------------
            HttpContext.Session.Remove("RegistroPendiente");

            // -----------------------
            // 5. REDIRECCIÓN FINAL
            // -----------------------
            TempData["Exito"] =
                resultado.Mensaje ?? Constants.MensajesSistema.EXITO;

            return RedirectToAction("Login");
        }

        // -----------------------
        // LOGIN
        // -----------------------

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var resultado = await _authService.IniciarSesion(model);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(
                    "",
                    resultado.Mensaje!
                );

                return View(model);
            }

            var usuario = resultado.Datos!;

            var claimsResult = await _authService.GenerarClaims(usuario);

            if (!claimsResult.Exito)
            {
                ModelState.AddModelError(
                    "",
                    claimsResult.Mensaje!
                );

                return View(model);
            }

            var claimsIdentity = new ClaimsIdentity(
                claimsResult.Datos!,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal);

            return RedirectToAction("Index", "Home");
        }

        // -----------------------
        // LOGOUT
        // -----------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.CerrarSesion(HttpContext);

            return RedirectToAction("Login");
        }

        // -----------------------
        // FORGOT PASSWORD
        // -----------------------

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _authService.SolicitarRecuperacionContrasena(
                model.Email,
                Request.Scheme
            );

            TempData["Exito"] =
                Constants.MensajesSistema.ExisteEmaiInstrucciones;

            return RedirectToAction(nameof(ForgotPassword));
        }

        // -----------------------
        // RESET PASSWORD
        // -----------------------

        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = Constants.MensajesSistema.TokenInvalido;
                return RedirectToAction("Login");
            }

            return View(new ResetPasswordVM
            {
                Token = token
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var validacion = await _authService.ValidarToken(model.Token);

            if (!validacion.Exito || validacion.Datos == false)
            {
                TempData["Error"] = validacion.Mensaje
                    ?? Constants.MensajesSistema.TokenInvalido;

                return RedirectToAction("Login");
            }

            var resultado = await _authService.CambiarContrasena(
                model.Token,
                model.Password
            );

            if (!resultado.Exito)
            {
                ModelState.AddModelError(
                    "",
                    resultado.Mensaje!
                );

                return View(model);
            }

            TempData["Exito"] =
                resultado.Mensaje
                ?? Constants.MensajesSistema.EXITO;

            return RedirectToAction("Login");
        }
    }
}