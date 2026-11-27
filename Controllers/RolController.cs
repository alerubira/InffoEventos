using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class RolController : Controller
    {
        private readonly IRolRepository _rolRepository;
        private readonly IRolService _rolService;

        public RolController(IRolRepository rolRepository, IRolService rolService)
        {
            _rolRepository = rolRepository;
            _rolService = rolService;
        }
    
        public IActionResult Index()
        {
            var roles = _rolRepository.ObtenerRoles().Result;
            return View(roles);
        }
        
        [HttpGet]
        public IActionResult Create()
        {
             ViewBag.EsEdicion = false;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Rol model)
        {
            if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            
            var resultado = _rolService.CrearRol(model).Result;

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al crear el rol.");
                 ViewBag.EsEdicion = false;
                return View(model);
            }
            TempData["Exito"] = resultado.Mensaje ?? "Rol creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
         [HttpGet]
        public IActionResult Edit(int id)
        {
            var resultado = _rolService.ObtenerRolPorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "rol no encontrado");
                 return View("Create");
            }
              ViewBag.EsEdicion = true;
             return View("Create", resultado.Datos);
        }

        [HttpPost]
        public IActionResult Edit(Rol model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EsEdicion = true;
                return View(model);
            }
            var resultado = _rolService.EditarRol(model).Result;
            if (!resultado.Exito )
            {
               ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "Error al Editar el rol.");
                 return View("Create");
            }

            TempData["Exito"] = resultado.Mensaje ?? "Rol actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
         public IActionResult Delete(int id)
        {
             var resultado = _rolService.ObtenerRolPorId(id).Result;
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "rol no encontrado");
                 return View("Create");
            }
            return View(resultado.Datos);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Rol model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Lógica para eliminar roles
            var resultado = await _rolService.EliminarRol(model.idRol);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al eliminar el rol.");
                return View(model);
            }
            TempData["Exito"] = resultado.Mensaje ?? "Rol eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}