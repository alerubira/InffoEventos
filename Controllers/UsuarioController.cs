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
        
        private readonly IUsuarioActualService _usuarioActual;
        public UsuarioController( IUsuarioService usuarioService, IUsuarioActualService usuarioActual)
        {
            
            _usuarioService = usuarioService;
            _usuarioActual = usuarioActual;
        }
        [HttpGet]
        public IActionResult Index()
        {
            
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Detalle()
        {
           

            var usuario = await _usuarioService.ObtenerUsuarioDetalleVM();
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
           

            var usuario = await _usuarioService.ObtenerUsuarioEditVM();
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

            var resultado=await _usuarioService.EditarUsuario(model);
            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al editar el perfil.");
                return View(model);
            }
           

                    TempData["Exito"] =
                resultado.Mensaje ?? "Perfil editado exitosamente.";

            return RedirectToAction(nameof(Detalle));
        }
        [HttpGet]
        public IActionResult EditPassword()
        { 
             int? idUsuario = _usuarioActual.IdUsuario;
            if (idUsuario == null)
            {
                TempData["Error"] = "Usuario no encontrado.";
                return RedirectToAction("Login", "Auth");
             }
             UsuarioEditarPasswordVM vm =
            new UsuarioEditarPasswordVM
            {
                IdUsuario = idUsuario.Value
            };
            
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> EditPassword(UsuarioEditarPasswordVM model)
        { 
            
            var resultado=await _usuarioService.EditarPassword(model);
            if (!resultado.Exito)            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al editar la contraseña.");
                return View(model);
            }
           

                TempData["Exito"] =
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
           
            
            var resultado = await _usuarioService.ActualizarLogo(logo, idUsuario);
            if (!resultado.Exito)            {
                TempData["Error"] = resultado.Mensaje ?? "Error al actualizar el logo.";
                return RedirectToAction(nameof(Detalle));
            }
            TempData["Exito"] = "Logo actualizado correctamente.";

            return RedirectToAction(nameof(Detalle));
        }
         [HttpPost]
        public async Task<IActionResult> ActualizarBanner( int idUsuario,IFormFile banner)
        {
            if (banner == null || banner.Length == 0)
            {
                TempData["Error"] = "Debe seleccionar una imagen.";
                return RedirectToAction(nameof(Detalle));
            }
           
            
            var resultado = await _usuarioService.ActualizarBanner(banner, idUsuario);
            if (!resultado.Exito)            {
                TempData["Error"] = resultado.Mensaje ?? "Error al actualizar el banner.";
                return RedirectToAction(nameof(Detalle));
            }
            TempData["Exito"] = "Banner actualizado correctamente.";

            return RedirectToAction(nameof(Detalle));
        }
        [HttpGet]
        [Authorize(Policy = "Administrador")]
        public IActionResult AccionesAdministrador()
        {
            return View();
        }
    }
}