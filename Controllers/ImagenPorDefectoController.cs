using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.ViewModels;
using InffoEventos.ClasesCentralizada;
using InffoEventos.Enums;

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
        public IActionResult Index()
        {
            return View(ImagenesPorDefecto.Lista);
        }
         [HttpGet]
        public IActionResult Create()
        {
             ViewBag.EsEdicion = false;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ImagenPorDefectoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                 ViewBag.EsEdicion = false;
                return View(model);
            }

            var resultado=await _imagenPorDefectoService.CrearImagenPorDefecto(model);
            if (!resultado.Exito)
            {
                 ModelState.AddModelError("", resultado.Mensaje ?? "Error al subir imagen.");
                  ViewBag.EsEdicion = false;
                return View(model);
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(TipoImagen tipoImagen)
        {
            ViewBag.EsEdicion = true;

            var model = new ImagenPorDefectoViewModel
            {
                TipoImagen = tipoImagen,
                RutaActual = ObtenerRutaImagen(tipoImagen)
            };

            return View("Create", model);
        }
        private string? ObtenerRutaImagen(TipoImagen tipoImagen)
        {
            return ImagenesPorDefecto.Lista
                .FirstOrDefault(x => x.TipoImagen == tipoImagen)
                ?.Ruta;
        }
    }
}
      