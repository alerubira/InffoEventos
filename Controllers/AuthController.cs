using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using InffoEventos.Services.Interfaces;
using InffoEventos.ViewModels;
using System.Security.Claims;

namespace InffoEventos.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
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

            try
            {
                await _authService.Registrar(model);

                TempData["Success"] = "Usuario registrado correctamente.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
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

            var usuario = await _authService.IniciarSesion(model);

            if (usuario == null)
            {
                ModelState.AddModelError("", "Email o contraseña incorrectos.");
                return View(model);
            }

            var claims = await _authService.GenerarClaims(usuario);

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal);

            return RedirectToAction("Index", "Evento");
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

            TempData["Success"] =
                "Si el correo existe, enviaremos instrucciones para recuperar la contraseña.";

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
                TempData["Error"] = "El enlace es inválido o expiró.";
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

            bool valido = await _authService.ValidarToken(model.Token);

            if (!valido)
            {
                TempData["Error"] = "El enlace es inválido o expiró.";
                return RedirectToAction("Login");
            }

            try
            {
                await _authService.CambiarContrasena(
                    model.Token,
                    model.Password
                );

                TempData["Success"] =
                    "La contraseña fue actualizada correctamente.";

                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }
    }
}