using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class PromocionController : Controller
    {
        private readonly IPromocionRepository _promocionRepository;
        private readonly IPromocionService _promocionService;

        public PromocionController(IPromocionRepository promocionRepository, IPromocionService promocionService)
        {
            _promocionRepository = promocionRepository;
            _promocionService = promocionService;
        }
    
        public async Task<IActionResult> Index()
        {
            var resultado =await _promocionService.ObtenerPromociones();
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
            return View(new Promocion
            {
                FechaInicio = DateTime.Now,
                FechaFin = DateTime.Now.AddMonths(1),
                Activa = true
            });
            
        }
        [HttpPost]
        public async Task<IActionResult> Create(Promocion model)
        {
             if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            var resultado = await _promocionService.CrearPromocion(model);
           if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al crear el rol.");
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            TempData["Exito"] = resultado.Mensaje ?? "Promoción creada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var resultado = await _promocionService.ObtenerPromocionPorId(id);
            if (!resultado.Exito)
            {
                 ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "rol no encontrado");
                 return View("Create");
            }
             ViewBag.EsEdicion = true;
            return View("Create",resultado.Datos);
         }
        [HttpPost]
        public async Task<IActionResult> Edit(Promocion model)
        {
             if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = true;
                return View("Create",model);
            }
            var resultado = await _promocionService.EditarPromocion(model);
           if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al editar el rol.");
                 ViewBag.EsEdicion = true;
                return View("Create",model);
            }
           TempData["Exito"] = resultado.Mensaje ?? "Promoción editada exitosamente.";
            return RedirectToAction(nameof(Index));
        } 
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var resultado = await _promocionService.ObtenerPromocionPorId(id);
            if (!resultado.Exito)            {
                 ModelState.AddModelError("", resultado.Mensaje ?? "rol no encontrado");
                 return RedirectToAction(nameof(Index));
            }

            return View(resultado.Datos);
         }
          [HttpPost]
        public async Task<IActionResult> Delete(Promocion model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Lógica para eliminar roles
            var resultado = await _promocionService.EliminarPromocion(model.IdPromocion);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al eliminar el rol.");
                return View(model);
            }

            TempData["Exito"] = resultado.Mensaje ?? "Promoción eliminada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}