using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;
using InffoEventos.ViewModels;
using InffoEventos.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using InffoEventos.Extensions;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class DenunciaController : Controller
    {
        private readonly IDenunciaService _denunciaService;
        private readonly IEventoService _eventosService;
        private readonly ITipoDenunciaService _TipoDenunciaService;
         private readonly IEmailVerificationService _emailVerificationService;
         private readonly IEventoUrlService _eventoUrlService;

        public DenunciaController( IDenunciaService denunciaService, 
        IEventoService eventosService, 
        ITipoDenunciaService tipoDenunciaService,
        IEmailVerificationService emailVerificationService,
        IEventoUrlService eventoUrlService)
        {
            
            _denunciaService = denunciaService;
            _eventosService = eventosService;
            _TipoDenunciaService = tipoDenunciaService;
            _emailVerificationService = emailVerificationService;
            _eventoUrlService = eventoUrlService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var denuncias = await _denunciaService.ObtenerDenuncias(null);
            if (!denuncias.Exito || denuncias.Datos == null)
            {
                ModelState.AddModelError(
                    "",
                    denuncias.Mensaje!
                );
                return View();
            }
            return View(denuncias.Datos);
        }
        [HttpGet]
        public async Task<IActionResult> Filtrar(bool? activa)
        {
            var denuncias = await _denunciaService.ObtenerDenuncias(activa);

            if (!denuncias.Exito || denuncias.Datos == null)
            {
                ModelState.AddModelError(
                    "",
                    denuncias.Mensaje!
                );

                return PartialView("Denuncia/_TablaDenuncias", new List<Denuncia>());
            }

            return PartialView("Denuncia/_TablaDenuncias", denuncias.Datos);
        }
        [HttpGet]
        public async Task<IActionResult> Get(int idDenuncia)
        {
            var denuncia = await _denunciaService.ObtenerDenunciaPorId(idDenuncia);
            if (!denuncia.Exito || denuncia.Datos == null)
            {
                TempData["Error"] = denuncia.Mensaje;
                return RedirectToAction(nameof(Index));
            }
            var evento = denuncia.Datos.Evento;

            if (evento == null)
            {
                TempData["Error"] = "No se encontró el evento asociado a la denuncia.";
                return RedirectToAction(nameof(Index));
            }

            var enlaceEvento = _eventoUrlService.GenerarEnlaceEvento(evento.slug);

            if (!enlaceEvento.Exito)
            {
                TempData["Error"] = enlaceEvento.Mensaje;
                return RedirectToAction(nameof(Index));
            }

            evento.enlace = enlaceEvento.Datos;

            return View(denuncia.Datos);
                        
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int idDenuncia)
        {
            var resultado= await _denunciaService.EditarDenuncia(idDenuncia);
            if (resultado == null ||!resultado.Exito )
            {
                TempData["Error"] = resultado!.Mensaje ?? "Error al actualizar la denuncia.";
                return RedirectToAction(nameof(Index));
            }
            TempData["Exito"] = "Denuncia actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Create(int idEvento)
        {
            var evento = await _eventosService.ObtenerEventoCompleto(idEvento);
            if (!evento.Exito||evento.Datos == null)
            {
                 ModelState.AddModelError(
                    "",
                    evento.Mensaje!
                );
                 return View();
            } 
            var tiposDenuncia = await _TipoDenunciaService.ObtenerTiposDenuncia();
            if (!tiposDenuncia.Exito || tiposDenuncia.Datos == null)
            {
                ModelState.AddModelError(
                    "",
                    tiposDenuncia.Mensaje!
                );
                return View();
            }
             var crearDenunciaVM = new CrearDenunciaVM
            {
                idEvento = idEvento,
                nombreEvento = evento.Datos.titulo,
                TiposDenuncia = tiposDenuncia.Datos
            };
            return View(crearDenunciaVM);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrearDenunciaVM vModel)
        {
           if(!ModelState.IsValid)
                return View(vModel);

          
            
            HttpContext.Session.SetObjectAsJson(
                "DenunciaPendiente",
                vModel
            );

            var resultado =
                await _emailVerificationService
                    .GenerarCodigo(vModel.emailDenunciante);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(
                    "",
                    resultado.Mensaje!
                );

                return View(vModel);
            }

            return RedirectToAction(
                nameof(ConfirmarCodigo),
                new { email = vModel.emailDenunciante });
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ConfirmarCodigo(string email)
        {
             var model = new ConfirmarCodigoVM
            {
                Email = email
            };
            return View(model);
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarCodigo(ConfirmarCodigoVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // -----------------------
            // 1. VALIDAR CÓDIGO
            // -----------------------
            var validacion =
                await _emailVerificationService
                    .ValidarCodigo(model.Email, model.Codigo);

            if (!validacion.Exito)
            {
                ModelState.AddModelError("", validacion.Mensaje!);
                return View(model);
            }

            // -----------------------
            // 2. RECUPERAR CREARDENUNCIAVM DESDE SESSION
            // -----------------------
            var denuncia =
                HttpContext.Session
                    .GetObjectFromJson<CrearDenunciaVM>("DenunciaPendiente");

            if (denuncia == null)
            {
                TempData["Error"] =
                    Constants.MensajesSistema.SesionExpirada;

                   return RedirectToAction("Index", "Home");
            }

            // -----------------------
            // 3. CREAR LA DENUNCIA
            // -----------------------
            var resultado =
                await _denunciaService.CrearDenuncia(denuncia);

            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje!);
                return View(model);
            }

            // -----------------------
            // 4. LIMPIAR SESSION
            // -----------------------
            HttpContext.Session.Remove("DenunciaPendiente");

            // -----------------------
            // 5. REDIRECCIÓN FINAL
            // -----------------------
           

            TempData["Exito"] = "Denuncia creada exitosamente.";
            return RedirectToAction("Index", "Home");
        }

    }
}