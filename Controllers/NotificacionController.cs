using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "OrganizadorOAdministrador")]
    public class NotificacionController : Controller
    {
        private readonly INotificacionService _notificacionService;

        public NotificacionController( INotificacionService notificacionService)
        {
            _notificacionService = notificacionService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(int idEvento)
        {
            var resultado =await _notificacionService.ObtenerNotificacionesPorEvento(idEvento);
             if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al buscar notificaciones.");
                return View(idEvento);
            }
            return View(resultado.Datos);
        }
        [HttpGet]
        public IActionResult Create(int idEvento)
        {
            ViewBag.esEdicion=false;
             var model = new Notificacion
                {
                    idEvento = idEvento
                };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Notificacion model)
        {
            if (!ModelState.IsValid)
            {
                 ViewBag.esEdicion=false;
                return View(model);
            }
            
            var resultado =await  _notificacionService.CrearNotificacion(model);

            if (!resultado.Exito)
            {
                 ViewBag.esEdicion=false;
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al crear la notifiacion.");
                return View(model);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index), new { idEvento = model.idEvento });
        }
         [HttpGet]
        public async Task<IActionResult> Edit(int idNotificacion)
        {
            var result =await _notificacionService.ObtenerNotificacionPorId(idNotificacion);
            if (!result.Exito)
            {
                TempData["Error"] = result.Mensaje ?? "No se pudo obtener la notificación.";
                return RedirectToAction("IndexPersonal", "Evento");
            }
            ViewBag.esEdicion=true;
            return View("Create",result.Datos);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Notificacion model)
        {
           if (!ModelState.IsValid)
                {
                    ViewBag.esEdicion = true;
                    return View("Create", model);
                }

            var resultado = await _notificacionService.ModificarNotificacion(model);

                if (!resultado.Exito)
                {
                    ViewBag.esEdicion = true;
                    ModelState.AddModelError("", resultado.Mensaje ?? "Error al editar la notificación.");
                    return View("Create", model);
                }
            TempData["Exito"] = resultado.Mensaje ?? "Exito en la Operacion";    
            return RedirectToAction(nameof(Index), new { idEvento = model.idEvento });
        }

       [HttpPost]
        public async Task<IActionResult> Delete(int idNotificacion, int idEvento)
        {
            var resultado = await _notificacionService.EliminarNotificacion(idNotificacion);

            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje ?? "Error al eliminar la notificación.";
                return RedirectToAction(nameof(Index), new { idEvento });
            }
            TempData["Exito"] = resultado.Mensaje ?? "Operacion Exitosa";
            return RedirectToAction(nameof(Index), new { idEvento });
        }
    }
}
