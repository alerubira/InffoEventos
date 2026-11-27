using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class TipoEventoController : Controller
    {
        private readonly ITipoEventoRepository _tipoEventoRepository;
        private readonly ITipoEventoService _tipoEventoService;

        public TipoEventoController(ITipoEventoRepository tipoEventoRepository, ITipoEventoService tipoEventoService)
        {
            _tipoEventoRepository = tipoEventoRepository;
            _tipoEventoService = tipoEventoService;
        }
    
        public IActionResult Index()
        {
            var tipoEventos = _tipoEventoRepository.ObtenerTiposEvento().Result;
            return View(tipoEventos);
        }
        
        [HttpGet]
        public IActionResult Create()
        {
             ViewBag.EsEdicion = false;
            return View();
        }

        [HttpPost]
        public IActionResult Create(TipoEvento model)
        {
            if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            
            var resultado = _tipoEventoService.CrearTipoEvento(model).Result;

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al crear el tipo de evento.");
                 ViewBag.EsEdicion = false;
                return View(model);
            }
             TempData["Exito"] = resultado.Mensaje ?? "Tipo de evento creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
         [HttpGet]
        public IActionResult Edit(int id)
        {
            var resultado = _tipoEventoService.ObtenerTipoEventoPorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "tipo de evento no encontrado");
                 return View("Create");
            }
              ViewBag.EsEdicion = true;
             return View("Create", resultado.Datos);
        }

        [HttpPost]
        public IActionResult Edit(TipoEvento model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EsEdicion = true;
                return View(model);
            }
            var resultado = _tipoEventoService.EditarTipoEvento(model).Result;
            if (!resultado.Exito )
            {
               ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "Error al Editar el tipo de evento.");
                 return View("Create");
            }

             TempData["Exito"] = resultado.Mensaje ?? "Tipo de evento actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
         public IActionResult Delete(int id)
        {
             var resultado = _tipoEventoService.ObtenerTipoEventoPorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "tipo de evento no encontrado");
                 return View("Create");
            }
            return View(resultado.Datos);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(TipoEvento model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Lógica para eliminar tipos de evento
            var resultado = await _tipoEventoService.EliminarTipoEvento(model.idTipoEvento);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al eliminar el tipo de evento.");
                return View(model);
            }
             TempData["Exito"] = resultado.Mensaje ?? "Tipo de evento eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}