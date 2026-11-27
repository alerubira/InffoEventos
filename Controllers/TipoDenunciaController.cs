using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class TipoDenunciaController : Controller
    {
        private readonly ITipoDenunciaRepository _tipoDenunciaRepository;
        private readonly ITipoDenunciaService _tipoDenunciaService;

        public TipoDenunciaController(ITipoDenunciaRepository tipoDenunciaRepository, ITipoDenunciaService tipoDenunciaService)
        {
            _tipoDenunciaRepository = tipoDenunciaRepository;
            _tipoDenunciaService = tipoDenunciaService;
        }
    
        public IActionResult Index()
        {
            var tipoDenuncias = _tipoDenunciaRepository.ObtenerTiposDenuncia().Result;
            return View(tipoDenuncias);
        }
        
        [HttpGet]
        public IActionResult Create()
        {
             ViewBag.EsEdicion = false;
            return View();
        }

        [HttpPost]
         [ValidateAntiForgeryToken]
        public IActionResult Create(TipoDenuncia model)
        {
            if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            
            var resultado = _tipoDenunciaService.CrearTipoDenuncia(model).Result;

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al crear el tipo de denuncia.");
                 ViewBag.EsEdicion = false;
                return View(model);
            }
             TempData["Exito"] = resultado.Mensaje ?? "Tipo de denuncia creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
         [HttpGet]
        public IActionResult Edit(int id)
        {
            var resultado = _tipoDenunciaService.ObtenerTipoDenunciaPorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "tipo de denuncia no encontrado");
                 return View("Create");
            }
              ViewBag.EsEdicion = true;
             return View("Create", resultado.Datos);
        }

        [HttpPost]
         [ValidateAntiForgeryToken]
        public IActionResult Edit(TipoDenuncia model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EsEdicion = true;
                return View(model);
            }
            var resultado = _tipoDenunciaService.EditarTipoDenuncia(model).Result;
            if (!resultado.Exito )
            {
               ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "Error al Editar el tipo de denuncia.");
                 return View("Create");
            }
             TempData["Exito"] = resultado.Mensaje ?? "Tipo de denuncia actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
         public IActionResult Delete(int id)
        {
             var resultado = _tipoDenunciaService.ObtenerTipoDenunciaPorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "tipo de denuncia no encontrado");
                 return View("Create");
            }
            return View(resultado.Datos);
        }

        [HttpPost]
         [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(TipoDenuncia model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Lógica para eliminar tipos de denuncia
            var resultado = await _tipoDenunciaService.EliminarTipoDenuncia(model.idTipoDenuncia);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al eliminar el tipo de denuncia.");
                return View(model);
            }
                TempData["Exito"] = resultado.Mensaje ?? "Tipo de denuncia eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}