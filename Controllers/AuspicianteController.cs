using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.ViewModels;
using InffoEventos.Models;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "OrganizadorOAdministrador")]
    public class AuspicianteController : Controller
    {
        private readonly IAuspicianteService _auspicianteService;
        private readonly IPagoAuspicianteService _pagoAuspicianteService;

        public AuspicianteController(IAuspicianteService auspicianteService,
        IPagoAuspicianteService pagoAuspicianteService)
        {
            _auspicianteService = auspicianteService;
            _pagoAuspicianteService = pagoAuspicianteService;
        }
        
    
        public async Task<IActionResult> Index(int idEvento)
        {
            var vm = new AuspicianteIndexVM
            {
                IdEvento = idEvento
            };
            var resultado =await _auspicianteService.ObtenerAuspiciantesPorEvento(idEvento);
            if (!resultado.Exito)
            {
                  ModelState.AddModelError("", resultado.Mensaje ?? "Error al buscar los auspiciantes.");
                  return View(vm);
            }
            var capacidadAuspiciantes=await _pagoAuspicianteService.ObtenerCapacidadAuspiciantes(idEvento);
             if (!capacidadAuspiciantes.Exito)
            {
                  ModelState.AddModelError("", resultado.Mensaje ?? "Error al buscar los auspiciantes.");
                  return View(vm);
            }
            var cantidadAuspiciantes=await _auspicianteService.ObtenerCantidadAuspiciantesPorEvento(idEvento);
              if (!cantidadAuspiciantes.Exito)
            {
                  ModelState.AddModelError("", resultado.Mensaje ?? "Error al buscar los auspiciantes.");
                  return View(vm);
            }
            if (resultado.Datos == null)
            {
                ModelState.AddModelError("", resultado.Mensaje ?? "Error al buscar los auspiciantes.");
                  return View(vm);
            }
            vm.Auspiciantes = resultado.Datos;
            vm.CantidadAuspiciantes = cantidadAuspiciantes.Datos;
            vm.CapacidadAuspiciantes = capacidadAuspiciantes.Datos;
            return View(vm);
        }
        [HttpGet]
        public IActionResult Create (int idEvento)
        {
            var vm = new AuspicianteVM
        {
            IdEvento = idEvento
        };
         ViewBag.EsEdicion = false;
        return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuspicianteVM vm)
        {
            if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = false;
                return View(vm);
            }
             var auspiciante = new Auspiciante
            {
                idEvento = vm.IdEvento,
                nombre = vm.Nombre,
                datosComplementarios = vm.DatosComplementarios
            };

            var resultado = await _auspicianteService.CrearAuspiciante(
                auspiciante,vm.BannerAuspiciante);
            if (!resultado.Exito)
            {  
                 ViewBag.EsEdicion = false;
                 ModelState.AddModelError("", resultado.Mensaje!);
                return View(vm);
            }  
             TempData["Exito"] = resultado.Mensaje;
             return RedirectToAction("Index", "Auspiciante", new { idEvento = vm.IdEvento });  

        }    
         [HttpGet]
        public async Task<IActionResult> Edit (int idAuspiciante)
        {
              var auspicianteVM = new AuspicianteVM
            {
                IdAuspiciante=idAuspiciante
               
            };
         var resultado =await _auspicianteService.ObtenerAuspiciantePorId(idAuspiciante);
            if (!resultado.Exito || resultado.Datos==null )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "Auspiciante no encontrado");
                 return View("Create",auspicianteVM);
            }
             
                
                auspicianteVM.IdEvento = resultado.Datos.idEvento;
                auspicianteVM.Nombre= resultado.Datos.nombre;
                auspicianteVM.DatosComplementarios = resultado.Datos.datosComplementarios;
                auspicianteVM.Imagen=resultado.Datos.imagen;
              ViewBag.EsEdicion = true;
             return View("Create", auspicianteVM);
        }   
         [HttpPost]
         [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit (AuspicianteVM vm)
        { 
            if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = true;
                return View("Create",vm);
            }
            var auspiciante = new Auspiciante
            {
                idAuspiciante=vm.IdAuspiciante,
                idEvento = vm.IdEvento,
                nombre = vm.Nombre,
                datosComplementarios = vm.DatosComplementarios
            };
            var resultado =await _auspicianteService.EditarAuspiciante(auspiciante,vm.BannerAuspiciante);
            if (!resultado.Exito )
            {
                ViewBag.EsEdicion = true;
                 ModelState.AddModelError("", resultado.Mensaje ?? "Auspiciante no encontrado");
                 return View("Create",vm);
            }
               TempData["Exito"] = resultado.Mensaje;
             return RedirectToAction("Index", "Auspiciante", new { idEvento = vm.IdEvento });  
        }  
        [HttpPost]
         [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete (int idAuspiciante,int idEvento)
        {
            var resultado = await _auspicianteService.EliminarAuspiciante(idAuspiciante);
            if (!resultado.Exito )
            {
                TempData["Error"] = resultado.Mensaje;
             return RedirectToAction("Index", "Auspiciante", new { idEvento = idEvento });
            }
            TempData["Exito"] = resultado.Mensaje;
             return RedirectToAction("Index", "Auspiciante", new { idEvento = idEvento });
        }
        //armar en la vista el boton y el formulario con el viewmodel completo y el corroborador
    }
}