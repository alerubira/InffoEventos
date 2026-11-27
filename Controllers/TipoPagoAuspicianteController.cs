using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class TipoPagoAuspicianteController : Controller
    {
        private readonly ITipoPagoAuspicianteRepository _tipoPagoAuspicianteRepository;
        private readonly ITipoPagoAuspicianteService _tipoPagoAuspicianteService;

        public TipoPagoAuspicianteController(ITipoPagoAuspicianteRepository tipoPagoAuspicianteRepository, ITipoPagoAuspicianteService tipoPagoAuspicianteService)
        {
            _tipoPagoAuspicianteRepository = tipoPagoAuspicianteRepository;
            _tipoPagoAuspicianteService = tipoPagoAuspicianteService;
        }
    
        public IActionResult Index()
        {
            var resultado =_tipoPagoAuspicianteService.ObtenerTiposPagoAuspiciante().Result;
            if (!resultado.Exito)
            {
                  ModelState.AddModelError("", resultado.Mensaje ?? "Error al buscar los tipos de pago para el auspiciante.");
                  return View();
            }
            return View(resultado.Datos);
        }
        
        [HttpGet]
        public IActionResult Create()
        {
             ViewBag.EsEdicion = false;
            return View();
        }

        [HttpPost]
        public IActionResult Create(TipoPagoAuspiciante model)
        {
            if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            
            var resultado = _tipoPagoAuspicianteService.CrearTipoPagoAuspiciante(model).Result;

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al crear el tipo de pago para el auspiciante.");
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            TempData["Exito"] = resultado.Mensaje ?? "Tipo de pago para el auspiciante creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
         [HttpGet]
        public IActionResult Edit(int id)
        {
            var resultado = _tipoPagoAuspicianteService.ObtenerTipoPagoAuspiciantePorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "tipo de pago para el auspiciante no encontrado");
                 return View("Create");
            }
              ViewBag.EsEdicion = true;
             return View("Create", resultado.Datos);
        }

        [HttpPost]
        public IActionResult Edit(TipoPagoAuspiciante model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EsEdicion = true;
                return View(model);
            }
            var resultado = _tipoPagoAuspicianteService.EditarTipoPagoAuspiciante(model).Result;
            if (!resultado.Exito )
            {
               ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "Error al Editar el tipo de pago para el auspiciante.");
                 return View("Create");
            }

            TempData["Exito"] = resultado.Mensaje ?? "Tipo de pago para el auspiciante actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
         public IActionResult Delete(int id)
        {
             var resultado = _tipoPagoAuspicianteService.ObtenerTipoPagoAuspiciantePorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "tipo de pago para el auspiciante no encontrado");
                 return View("Create");
            }
            return View(resultado.Datos);
        }

      [HttpPost]
        public async Task<IActionResult> Delete(TipoPagoAuspiciante model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var resultado =
                await _tipoPagoAuspicianteService.EliminarTipoPagoAuspiciante(model.Id);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ??
                    "Error al eliminar el tipo de pago para el auspiciante.");

                return View(model);
            }

            TempData["Exito"] = resultado.Mensaje ??
                "Tipo de pago para el auspiciante eliminado correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}