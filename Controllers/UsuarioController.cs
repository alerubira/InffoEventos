using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using InffoEventos.ViewModels;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize]
    public class UsuarioController : Controller
    {
        
        private readonly IUsuarioService _usuarioService;

        public UsuarioController( IUsuarioService usuarioService)
        {
            
            _usuarioService = usuarioService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Detalle()
        {
             string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim))
            {
                return RedirectToAction("Login", "Auth");
            }

            int id = int.Parse(idClaim);

            var usuario = await _usuarioService.ObtenerUsuarioPorId(id);
                if (!usuario.Exito)
                {
                    ModelState.AddModelError("", usuario.Mensaje ?? "Usuario no encontrado.");
                    return RedirectToAction("Login", "Auth");
                }
            return View(usuario.Datos);
        }
        [HttpGet]
        public async Task<IActionResult> EditPerfil()
        {
             string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim))
            {
                return RedirectToAction("Login", "Auth");
            }

            int id = int.Parse(idClaim);

            var usuario = await _usuarioService.ObtenerUsuarioPorIdEdit(id);
                if (!usuario.Exito)
                {
                    ModelState.AddModelError("", usuario.Mensaje ?? "Usuario no encontrado.");
                    return RedirectToAction("Login", "Auth");
                }
            return View(usuario.Datos);
        }
         [HttpPost]
        public async Task<IActionResult> EditPerfil(UsuarioEditarVM model)
        {
             string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim))
            {
                return RedirectToAction("Login", "Auth");
            }

            int id = int.Parse(idClaim);
            var resultado=await _usuarioService.EditarUsuario(model,id);
            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al editar el perfil.");
                return View(model);
            }
           

                    TempData["Success"] =
                resultado.Mensaje ?? "Perfil editado exitosamente.";

            return RedirectToAction(nameof(Detalle));
        }
        [HttpGet]
        public async Task<IActionResult> EditPassword()
        { 
              string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim))
            {
                return RedirectToAction("Login", "Auth");
            }

            int id = int.Parse(idClaim);
             UsuarioEditarPasswordVM vm =
        new UsuarioEditarPasswordVM
        {
            IdUsuario = int.Parse(idClaim)
        };
           
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> EditPassword(UsuarioEditarPasswordVM model)
        { 
              string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim))
            {
                return RedirectToAction("Login", "Auth");
            }
            int id = int.Parse(idClaim);
            var resultado=await _usuarioService.EditarPassword(model,id);
            if (!resultado.Exito)            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al editar la contraseña.");
                return View(model);
            }
           

                TempData["Success"] =
                resultado.Mensaje ?? "Contraseña editada exitosamente.";

         
           
            return RedirectToAction(nameof(Detalle));
        }
        [HttpPost]
        public async Task<IActionResult> ActualizarLogo( int idUsuario,IFormFile logo)
        {
            if (logo == null || logo.Length == 0)
            {
                TempData["Error"] = "Debe seleccionar una imagen.";
                return RedirectToAction(nameof(Detalle));
            }
              string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idClaim))
            {
                return RedirectToAction("Login", "Auth");
            }
            int id = int.Parse(idClaim);
            
            var resultado = await _usuarioService.ActualizarLogo(logo, idUsuario, id);
            if (!resultado.Exito)            {
                TempData["Error"] = resultado.Mensaje ?? "Error al actualizar el logo.";
                return RedirectToAction(nameof(Detalle));
            }
            TempData["Success"] = "Logo actualizado correctamente.";

            return RedirectToAction(nameof(Detalle));
        }
    }
}