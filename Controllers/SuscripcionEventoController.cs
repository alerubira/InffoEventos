using InffoEventos.Extensions;
using InffoEventos.Services.Interfaces;
using InffoEventos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InffoEventos.Controllers
{
    [AllowAnonymous]
    public class SuscripcionEventoController : Controller
    {
        private const string SuscripcionPendienteKey = "SuscripcionEventoPendiente";
        private readonly ISuscripcionEventoService _suscripcionService;

        public SuscripcionEventoController(ISuscripcionEventoService suscripcionService)
        {
            _suscripcionService = suscripcionService;
        }

        [HttpGet]
        public async Task<IActionResult> Crear(int idEvento, string slug)
        {
            var evento = await _suscripcionService.ObtenerNombreEventoPublico(idEvento);
            if (!evento.Exito || evento.Datos == null)
            {
                TempData["Error"] = "El evento ya no está disponible para inscripciones.";
                return RedirigirEventoPublico(slug);
            }

            return View(new SuscripcionEventoVM
            {
                IdEvento = idEvento,
                NombreEvento = evento.Datos,
                SlugEvento = slug
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(SuscripcionEventoVM model)
        {
             if (model.Endpoint == null ||
                model.P256dh == null ||
                model.Auth == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "La suscripción a las notificaciones no está disponible. Debes autorizar las notificaciones para continuar."
                );
            }

            if (!ModelState.IsValid)
                return View(model);

            var resultado = await _suscripcionService.SolicitarVerificacion(model);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje!);
                return View(model);
            }

            model.Email = model.Email.Trim().ToLowerInvariant();
            HttpContext.Session.SetObjectAsJson(SuscripcionPendienteKey, model);
            return RedirectToAction(nameof(ConfirmarCodigo));
        }

        [HttpGet]
        public IActionResult ConfirmarCodigo()
        {
            var suscripcion = ObtenerSuscripcionPendiente();
            if (suscripcion == null)
                return RedirigirInicioConSesionExpirada();

            return View(new ConfirmarSuscripcionVM { Email = suscripcion.Email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarCodigo(ConfirmarSuscripcionVM model)
        {
            var suscripcion = ObtenerSuscripcionPendiente();
            if (suscripcion == null)
                return RedirigirInicioConSesionExpirada();

            model.Email = suscripcion.Email;
            if (!ModelState.IsValid)
                return View(model);

            var resultado = await _suscripcionService
                .ConfirmarSuscripcion(suscripcion, model.Codigo);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje!);
                return View(model);
            }

            HttpContext.Session.Remove(SuscripcionPendienteKey);
            TempData["Exito"] = resultado.Mensaje;
            return RedirectToRoute("EventoPublico", new { slug = suscripcion.SlugEvento });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReenviarCodigo()
        {
            var suscripcion = ObtenerSuscripcionPendiente();
            if (suscripcion == null)
                return RedirigirInicioConSesionExpirada();

            var resultado = await _suscripcionService.SolicitarVerificacion(suscripcion);
            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction(nameof(ConfirmarCodigo));
            }

            TempData["Exito"] = "Te enviamos un nuevo código de verificación.";
            return RedirectToAction(nameof(ConfirmarCodigo));
        }

        private SuscripcionEventoVM? ObtenerSuscripcionPendiente() =>
            HttpContext.Session.GetObjectFromJson<SuscripcionEventoVM>(SuscripcionPendienteKey);

        private IActionResult RedirigirInicioConSesionExpirada()
        {
            TempData["Error"] = "La sesión de inscripción expiró. Volvé a intentarlo.";
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirigirEventoPublico(string? slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
                return RedirectToAction("Index", "Home");

            return RedirectToRoute("EventoPublico", new { slug });
        }
    }
}
