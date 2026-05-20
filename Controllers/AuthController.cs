using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using InffoEventos.Services.Interfaces;
using InffoEventos.ViewModels;
using System.Security.Claims;
using InffoEventos.Constants;
using InffoEventos.Models;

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

            var resultado = await _authService.Registrar(model);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(
                    "",
                    resultado.Mensaje!
                );

                return View(model);
            }

            TempData["Success"] = resultado.Mensaje
                ?? MensajesSistema.EXITO;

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

            TempData["Success"] =
                resultado.Mensaje
                ?? Constants.MensajesSistema.EXITO;

            return RedirectToAction("Login");
        }
    }
}