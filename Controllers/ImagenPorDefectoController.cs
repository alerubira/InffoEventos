using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.ViewModels;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class ImagenPorDefectoController : Controller
    {
        private readonly IImagenPorDefectoService _imagenPorDefectoService;

        public ImagenPorDefectoController(IImagenPorDefectoService imagenPorDefectoService)
        {
            _imagenPorDefectoService = imagenPorDefectoService;
        }
         [HttpGet]
        public IActionResult Create()
        {
             
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ImagenPorDefectoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var resultado=await _imagenPorDefectoService.CrearImagenPorDefecto(model);
            if (!resultado.Exito)
            {
                 ModelState.AddModelError("", resultado.Mensaje ?? "Error al subir imagen.");
                return View(model);
            }
            return RedirectToAction("Index","Evento");
        }
    }
}
      