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
    public class PagoEventoController : Controller
    {
        private readonly IPagoEventoService _pagoEventoService;
        private readonly ITipoPagoEventoService _tipoPagoEventoService;
              public PagoEventoController(
          
            IPagoEventoService pagoEventoService,
            ITipoPagoEventoService tipoPagoEventoService)
        {
            _pagoEventoService = pagoEventoService;
            _tipoPagoEventoService = tipoPagoEventoService;
        }
        [Authorize(Policy = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Index()
        { 
           var pagosEvento =await _pagoEventoService.ObtenerTodosPagosEvento(null,null,null);
            if (!pagosEvento.Exito)
            {
                ModelState.AddModelError("", pagosEvento.Mensaje ?? "Error interno.");
                return View();
            }
            return View(pagosEvento.Datos);
        }
        [Authorize(Policy = "Administrador")]
         [HttpGet]
        public async Task<IActionResult> Filtrar(bool? factura,bool? facturaEntregada, EstadoPago? estado)
        {
            var pagosEventos = await _pagoEventoService.ObtenerTodosPagosEvento(factura,facturaEntregada,estado);

            if (!pagosEventos.Exito || pagosEventos.Datos == null)
            {
                ModelState.AddModelError(
                    "",
                    pagosEventos.Mensaje!
                );

                return PartialView("PagoEvento/_TablaPagosEvento", new List<PagoEvento>());
            }

            return PartialView("PagoEvento/_TablaPagosEvento", pagosEventos.Datos);
        }
         [Authorize(Policy = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> Get(int idPago)
        { 
           var pagoEvento =await _pagoEventoService.ObtenerPagoEventoPorId(idPago);
            if (!pagoEvento.Exito)
            {
                ModelState.AddModelError("", pagoEvento.Mensaje ?? "Error interno.");
                return View();
            }
            return View(pagoEvento.Datos);
        }
         [HttpGet]
        public async Task<IActionResult> Create(int idEvento)
        {
           var tiposPagoEvento = await _tipoPagoEventoService.ObtenerTiposPagoEvento();
            if (!tiposPagoEvento.Exito)
            {
                ModelState.AddModelError("", tiposPagoEvento.Mensaje ?? "Error interno.");
                  ViewBag.TiposPagoEvento = tiposPagoEvento.Datos;
                return View(cargarDatos(idEvento));
    
            }
            ViewBag.TiposPagoEvento = tiposPagoEvento.Datos;

            return View(cargarDatos(idEvento));
        }
        
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PagoEvento model)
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
                var tiposPagoEvento = await _tipoPagoEventoService.ObtenerTiposPagoEvento();

                if (!tiposPagoEvento.Exito)
                {
                    ModelState.AddModelError(
                        "",
                        tiposPagoEvento.Mensaje ?? "Error interno.");

                    ViewBag.TiposPagoEvento = tiposPagoEvento.Datos;

                    return View(cargarDatos(model.idEvento));
                }

                ViewBag.TiposPagoEvento = tiposPagoEvento.Datos;

                return View(cargarDatos(model.idEvento));
            }

            var result = await _pagoEventoService.CrearPagoEvento(model);

            if (!result.Exito)
            {
                var tiposPagoEvento = await _tipoPagoEventoService.ObtenerTiposPagoEvento();

                if (!tiposPagoEvento.Exito)
                {
                    ModelState.AddModelError(
                        "",
                        tiposPagoEvento.Mensaje ?? "Error interno.");

                    ViewBag.TiposPagoEvento = tiposPagoEvento.Datos;

                    return View(cargarDatos(model.idEvento));
                }

                ViewBag.TiposPagoEvento = tiposPagoEvento.Datos;

                ModelState.AddModelError(
                    "",
                    result.Mensaje ?? "Error interno.");

                return View(cargarDatos(model.idEvento));
            }
             TempData["Exito"] = result.Mensaje ?? "Pago Realizado correctamente."; 
            return RedirectToAction(
                "Preview",
                "Evento",
                new { id = model.idEvento });
        }
        [HttpPost]
         [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int idPago)
        {
            var result = await _pagoEventoService.ModificarPagoEvento(idPago);
            if (!result.Exito)
            {
                TempData["Error"] = result.Mensaje ?? "Ocurrió un error al modificar el pago.";
                return RedirectToAction("Get", new { idPago = idPago });
            }
            TempData["Exito"] = result.Mensaje ?? "Pago actualizado correctamente.";  
            return RedirectToAction("Get", new { idPago = result.Datos!.idPago });
        }
        private PagoEvento cargarDatos(int idEvento)
        {
           
            return new PagoEvento
            {
                idEvento = idEvento,
                estadoPago=EstadoPago.Pendiente,
                 importeDescuento = 0
            };
        }
       
    }
}