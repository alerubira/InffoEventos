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

        [HttpGet]
        public IActionResult Index()
        { 
           //traer los tipos de pago y armar la vista
            return View();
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
        public async Task<IActionResult> Create(PagoAuspiciante model)
        {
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