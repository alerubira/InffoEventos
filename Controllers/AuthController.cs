using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Security;
using InffoEventos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Constants;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using InffoEventos.Services.Interfaces;

namespace InffoEventos.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordService _passwordService;
        private readonly IEmailService _emailService;

        public AuthController(
            AppDbContext context,
            PasswordService passwordService,
            IEmailService emailService)
        {
            _context = context;
            _passwordService = passwordService;
             _emailService = emailService;
        }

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
            {
                return View(model);
            }

            bool emailExiste = await _context.Usuario
                .AnyAsync(u => u.email == model.Email);

            if (emailExiste)
            {
                ModelState.AddModelError(
                    "Email",
                    "El email ya se encuentra registrado.");

                return View(model);
            }

            string passwordHash =
                _passwordService.HashPassword(model.Password);

            Usuario usuario = new Usuario
            {
                nombre = model.Nombre,
                apellido = model.Apellido,
                email = model.Email,
                claveHash = passwordHash,
                telefono = model.Telefono,
                nombreOrganizacion = model.NombreOrganizacion,
                idRol= RolesSistema.Organizador,
                 fechaRegistro = DateTime.UtcNow
            };

            _context.Usuario.Add(usuario);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Usuario registrado correctamente.";

            return RedirectToAction("Login");
        }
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
            {
                return View(model);
            }

            var usuario = await _context.Usuario
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.email == model.Email);

            if (usuario == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email o contraseña incorrectos.");

                return View(model);
            }

            bool passwordValida = _passwordService.VerifyPassword(
                model.Password,
                usuario.claveHash);

            if (!passwordValida)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email o contraseña incorrectos.");

                return View(model);
            }

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    usuario.idUsuario.ToString()),

                new Claim(ClaimTypes.Name,
                    $"{usuario.nombre} {usuario.apellido}"),

                new Claim(ClaimTypes.Email,
                    usuario.email),

                new Claim(ClaimTypes.Role,
                    usuario.idRol.ToString())
            };

            ClaimsIdentity claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            ClaimsPrincipal claimsPrincipal =
                new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal);

            return RedirectToAction("Index", "Evento");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Auth");
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
    }
}