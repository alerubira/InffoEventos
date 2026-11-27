using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class TipoPagoEventoController : Controller
    {
        private readonly ITipoPagoEventoRepository _tipoPagoEventoRepository;
        private readonly ITipoPagoEventoService _tipoPagoEventoService;

        public TipoPagoEventoController(ITipoPagoEventoRepository tipoPagoEventoRepository, ITipoPagoEventoService tipoPagoEventoService)
        {
            _tipoPagoEventoRepository = tipoPagoEventoRepository;
            _tipoPagoEventoService = tipoPagoEventoService;
        }
    
        public IActionResult Index()
        {
            var resultado =_tipoPagoEventoService.ObtenerTiposPagoEvento().Result;
            if (!resultado.Exito)
            {
                  ModelState.AddModelError("", resultado.Mensaje ?? "Error al crear el rol.");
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
        public IActionResult Create(TipoPagoEvento model)
        {
            if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            
            var resultado = _tipoPagoEventoService.CrearTipoPagoEvento(model).Result;

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al crear el tipo de pago para el evento.");
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            TempData["Exito"] = resultado.Mensaje ?? "Tipo de pago para el evento creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
         [HttpGet]
        public IActionResult Edit(int id)
        {
            var resultado = _tipoPagoEventoService.ObtenerTipoPagoEventoPorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "tipo de pago para el evento no encontrado");
                 return View("Create");
            }
              ViewBag.EsEdicion = true;
             return View("Create", resultado.Datos);
        }

        [HttpPost]
        public IActionResult Edit(TipoPagoEvento model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EsEdicion = true;
                return View(model);
            }
            var resultado = _tipoPagoEventoService.EditarTipoPagoEvento(model).Result;
            if (!resultado.Exito )
            {
               ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "Error al Editar el tipo de pago para el evento.");
                 return View("Create");
            }

            TempData["Exito"] = resultado.Mensaje ?? "Tipo de pago para el evento actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
         public IActionResult Delete(int id)
        {
             var resultado = _tipoPagoEventoService.ObtenerTipoPagoEventoPorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "tipo de pago para el evento no encontrado");
                 return View("Create");
            }
            return View(resultado.Datos);
        }

        [HttpPost]
        public async Task<IActionResult>  Delete(TipoPagoEvento model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Lógica para eliminar roles
            var resultado = await _tipoPagoEventoService.EliminarTipoPagoEvento(model.Id);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al eliminar el tipo de pago para el evento.");
                return View(model);
            }
            TempData["Exito"] = resultado.Mensaje ?? "Tipo de pago para el evento eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}