using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Security;
using InffoEventos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using InffoEventos.Services.Interfaces;

namespace InffoEventos.Controllers
{
     [Authorize(Policy = "OrganizadorOAdministrador")]
    public class EventoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ITipoEventoService _tipoEventoService;
        private readonly IGeorefService _georefService;
        private readonly IEventoService _eventoService;
              public EventoController(
            AppDbContext context,
            ITipoEventoService tipoEventoService,
            IGeorefService georefService,
            IEventoService eventoService)
        {
            _context = context;
            _tipoEventoService = tipoEventoService;
            _georefService = georefService;
            _eventoService = eventoService;
        }

        [HttpGet]
        public IActionResult Index()
        { 
           
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> IndexPersonal()
        { 
            var eventos= await _eventoService.ObtenerEventosPorOrganizador();
            if (!eventos.Exito)
            {
                TempData["Error"] = eventos.Mensaje ?? "Ocurrió un error al cargar los eventos.";
                return RedirectToAction(nameof(Index));
            }

            return View(eventos.Datos);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
           await CargarCombosAsync();

            return View(new EventoCrearVM
            {
                pais = "Argentina",
                fechaEvento = DateTime.Today
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventoCrearVM vm)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync();
                return View(vm);
            }

            var resultado = await _eventoService.CrearBorradorAsync(vm);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(
                    string.Empty,
                    resultado.Mensaje ?? "Ocurrió un error al crear el evento.");

                await CargarCombosAsync();

                return View(vm);
            }

            TempData["Success"] = resultado.Mensaje;

           return RedirectToAction(nameof(Preview),
             new { id = resultado.Datos});
        }
        [HttpGet]
        public async Task<IActionResult> Preview(int id)
        {
           var resultado = await _eventoService.ObtenerEventoCompleto(id);

            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction(nameof(IndexPersonal));
            }
            if (resultado.Datos == null)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction(nameof(IndexPersonal));
            }
                ViewBag.EnlaceEvento =
               $"{Request.Scheme}://{Request.Host}/evento/{resultado.Datos.slug}";

            return View(resultado.Datos);
        }     
         [HttpGet]
        public async Task<IActionResult> ObtenerLocalidades(
            string provincia)
        {
            if (string.IsNullOrWhiteSpace(provincia))
            {
                return BadRequest();
            }

            var localidades =
                await _georefService.ObtenerLocalidadesAsync(
                    provincia);

            return Json(localidades);
        }
        private async Task CargarCombosAsync()
        {
            var tiposEventos = await _tipoEventoService.ObtenerTiposEvento();

            if (tiposEventos.Exito)
            {
                ViewBag.TiposEvento = new SelectList(
                    tiposEventos.Datos,
                    "idTipoEvento",
                    "nombre");
            }

            var provincias = await _georefService.ObtenerProvinciasAsync();

            ViewBag.Provincias = new SelectList(
                provincias,
                "nombre",
                "nombre");
        }
    }
}