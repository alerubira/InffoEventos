using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Security;
using InffoEventos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Constants;

namespace InffoEventos.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordService _passwordService;

        public AuthController(
            AppDbContext context,
            PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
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

            return RedirectToAction("Index", "Home");
        }
    }
}