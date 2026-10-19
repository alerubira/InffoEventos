using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Security;
using InffoEventos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Constants;
using InffoEventos.Enums;
using Microsoft.AspNetCore.Authorization;
using InffoEventos.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;
using InffoEventos.Services.Interfaces;

namespace InffoEventos.Controllers
{
     [Authorize(Policy = "OrganizadorOAdministrador")]
    public class PagoAuspicianteController : Controller
    {
        private readonly IPagoAuspicianteService _pagoAuspicianteService;
        private readonly ITipoPagoAuspicianteService _tipoPagoAuspicianteService;
              public PagoAuspicianteController(
          
            IPagoAuspicianteService pagoAuspicianteService,
            ITipoPagoAuspicianteService tipoPagoAuspicianteService)
        {
            _pagoAuspicianteService = pagoAuspicianteService;
            _tipoPagoAuspicianteService = tipoPagoAuspicianteService;
        }

         [Authorize(Policy = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Index()
        { 
           var pagosAuspiciantes =await _pagoAuspicianteService.ObtenerTodosPagosAuspiciantes(
            null,null,null
           );
            if (!pagosAuspiciantes.Exito)
            {
                ModelState.AddModelError("", pagosAuspiciantes.Mensaje ?? "Error interno.");
                return View();
            }
            return View(pagosAuspiciantes.Datos);
        }
        [Authorize(Policy = "Administrador")]
         [HttpGet]
        public async Task<IActionResult> Filtrar(bool? factura,bool? facturaEntregada, EstadoPago? estado)
        {
            var pagosAuspiciantes = await _pagoAuspicianteService.ObtenerTodosPagosAuspiciantes(factura,facturaEntregada,estado);

            if (!pagosAuspiciantes.Exito || pagosAuspiciantes.Datos == null)
            {
                ModelState.AddModelError(
                    "",
                    pagosAuspiciantes.Mensaje!
                );

                return PartialView("PagoAuspiciante/_TablaPagosAuspiciante", new List<PagoAuspiciante>());
            }

            return PartialView("PagoAuspiciante/_TablaPagosAuspiciante", pagosAuspiciantes.Datos);
        }
          [Authorize(Policy = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Get(int idPago)
        { 
           var pagoAuspiciante =await _pagoAuspicianteService.ObtenerPagoAuspiciantePorId(idPago);
            if (!pagoAuspiciante.Exito)
            {
                ModelState.AddModelError("", pagoAuspiciante.Mensaje ?? "Error interno.");
                return View();
            }
            return View(pagoAuspiciante.Datos);
        }
         [HttpGet]
        public async Task<IActionResult> Create(int idEvento)
        {
           var tiposPagoAuspiciante = await _tipoPagoAuspicianteService.ObtenerTiposPagoAuspiciante();
            if (!tiposPagoAuspiciante.Exito)
            {
                ModelState.AddModelError("", tiposPagoAuspiciante.Mensaje ?? "Error interno.");
                  ViewBag.TiposPagoAuspiciante = tiposPagoAuspiciante.Datos;
                return View(cargarDatos(idEvento));
    
            }
            ViewBag.TiposPagoAuspiciante = tiposPagoAuspiciante.Datos;

            return View(cargarDatos(idEvento));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PagoAuspiciante model)
        {
            if (!model.factura)
            {
                var claves = ModelState.Keys
                    .Where(k => k.StartsWith(
                        "DatosFacturacion.",
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var clave in claves)
                {
                    ModelState.Remove(clave);
                }
            }
            else if (model.DatosFacturacion == null)
            {
                ModelState.AddModelError(
                    "DatosFacturacion",
                    "Debe completar los datos de facturación.");
            }

            if (!ModelState.IsValid)
            {
               var tiposPagoAuspiciante = await _tipoPagoAuspicianteService.ObtenerTiposPagoAuspiciante();
                if (!tiposPagoAuspiciante.Exito)
                {
                    ModelState.AddModelError("", tiposPagoAuspiciante.Mensaje ?? "Error interno.");
                    ViewBag.TiposPagoAuspiciante = tiposPagoAuspiciante.Datos;
                    return View(cargarDatos(model.idEvento));
        
                }

                ViewBag.TiposPagoAuspiciante = tiposPagoAuspiciante.Datos;

                return View(cargarDatos(model.idEvento));
            }
            var result= await _pagoAuspicianteService.CrearPagoAuspiciante(model);
            if (!result.Exito)
            {
                var tiposPagoAuspiciante = await _tipoPagoAuspicianteService.ObtenerTiposPagoAuspiciante();
                if (!tiposPagoAuspiciante.Exito)
                {
                    ModelState.AddModelError("", tiposPagoAuspiciante.Mensaje ?? "Error interno.");
                    ViewBag.TiposPagoAuspiciante = tiposPagoAuspiciante.Datos;
                    return View(cargarDatos(model.idEvento));
        
                }
                ViewBag.TiposPagoAuspiciante = tiposPagoAuspiciante.Datos;
                ModelState.AddModelError("", result.Mensaje ?? "Error interno.");  
                return View(cargarDatos(model.idEvento));
                
            }
            TempData["Exito"] = "Pago creado correctamente.";
            return RedirectToAction("Index", "Auspiciante", new { idEvento = model.idEvento });
        }
        [HttpPost]
         [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int idPago)
        {
            var result = await _pagoAuspicianteService.ModificarPagoAuspiciante(idPago);
            if (!result.Exito)
            {
                TempData["Error"] = result.Mensaje ?? "Ocurrió un error al modificar el pago.";
                return RedirectToAction("Get", new { idPago = idPago });
            }
            TempData["Exito"] = result.Mensaje ?? "Pago actualizado correctamente.";  
            return RedirectToAction("Get", new { idPago = result.Datos!.idPagoAuspiciante });
        }

        private PagoAuspiciante cargarDatos(int idEvento)
        {
           
            return new PagoAuspiciante
            {
                idEvento = idEvento,
                estadoPago=EstadoPago.Pendiente,
                 importeDescuento = 0
            };
        }
       
    }
}