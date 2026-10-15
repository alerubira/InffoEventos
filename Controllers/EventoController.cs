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
using InffoEventos.Enums;

namespace InffoEventos.Controllers
{
     [Authorize(Policy = "OrganizadorOAdministrador")]
    public class EventoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ITipoEventoService _tipoEventoService;
        private readonly IGeorefService _georefService;
        private readonly IEventoService _eventoService;
        private readonly IEventoUrlService _eventoUrlService;
              public EventoController(
            AppDbContext context,
            ITipoEventoService tipoEventoService,
            IGeorefService georefService,
            IEventoService eventoService,
            IEventoUrlService eventoUrlService)
        {
            _context = context;
            _tipoEventoService = tipoEventoService;
            _georefService = georefService;
            _eventoService = eventoService;
            _eventoUrlService = eventoUrlService;
        }

        [HttpGet]
         [Authorize(Policy = "Administrador")]
        public async Task<IActionResult> Index()
        { 
           var eventosResult=await _eventoService.ObtenerEventos(null,null);
            if (!eventosResult.Exito)
            {
                 ModelState.AddModelError("", eventosResult.Mensaje ?? "Sin Eventos");
                  return View();
            }
            return View(eventosResult.Datos);
        }
         [HttpGet]
         [Authorize(Policy = "Administrador")]
        public async Task<IActionResult> Filtrar(EstadoEvento? estadoEvento,
        bool? vencidosEliminables)
        {
            var resultado = await _eventoService.ObtenerEventos(estadoEvento,vencidosEliminables);

            if (resultado.Datos == null ||!resultado.Exito )
            {
               ModelState.AddModelError("", resultado.Mensaje ?? "Sin Eventos");

                return PartialView("Evento/_TablaEventos", new List<Evento>());
            }

            return PartialView("Evento/_TablaEventos", resultado.Datos);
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
                await CargarCombosAsync(vm.idTipoEvento);
                return View(vm);
            }

            var resultado = await _eventoService.CrearBorradorAsync(vm);

            if (!resultado.Exito)
            {
                ModelState.AddModelError(
                    string.Empty,
                    resultado.Mensaje ?? "Ocurrió un error al crear el evento.");

                await CargarCombosAsync(vm.idTipoEvento);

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
                var enlaceEvento =_eventoUrlService.GenerarEnlaceEvento(resultado.Datos.slug);
            if (!enlaceEvento.Exito)
            {
                TempData["Error"] = enlaceEvento.Mensaje;
                return RedirectToAction(nameof(IndexPersonal));
            }
                ViewBag.EnlaceEvento=enlaceEvento.Datos;
              // $"{Request.Scheme}://{Request.Host}/evento/{resultado.Datos.slug}";
            await CargarCombosAsync(resultado.Datos.idTipoEvento,resultado.Datos.Ubicacion?.provincia,resultado.Datos.Ubicacion?.ciudad);
            return View(resultado.Datos);
        }  
         [HttpPost]
         [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarBannerEvento( int idEvento,IFormFile bannerEvento)
        {
            if (bannerEvento == null || bannerEvento.Length == 0)
            {
               TempData["Error"] = "Debe seleccionar una imagen.";
                return RedirectToAction(nameof(Preview), new { id = idEvento });
            }
           
            
            var resultado = await _eventoService.ActualizarBanner(idEvento, bannerEvento);
            if (!resultado.Exito)            {
                TempData["Error"] = resultado.Mensaje ?? "Error al actualizar el banner.";
                return RedirectToAction(nameof(Preview), new { id = idEvento });
            }
            TempData["Exito"] = "Banner actualizado correctamente.";

            return RedirectToAction(nameof(Preview), new { id = idEvento });
        } 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarDatosGeneralesEvento(DatosGeneralesEventoVM vm)
        {
           if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    exito = false,
                    errores
                });
            }

            var resultado = await _eventoService.ActualizarDatosGeneralesEvento(vm);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje ?? "Error al actualizar los datos generales del evento."
                });
            }
            if(resultado == null||resultado.Datos == null)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje =  "Error al actualizar los datos generales del evento."
                });
            }
            var enlaceEvento =_eventoUrlService.GenerarEnlaceEvento(resultado.Datos.Slug);
            if (!enlaceEvento.Exito)
            {
                 return BadRequest(new
                {
                    exito = false,
                    mensaje = enlaceEvento.Mensaje ?? "Error al armar el enlace"
                });
            }
            return Ok(new
            {
                exito = true,
                mensaje = "Datos generales del evento actualizados correctamente.",
                datos = resultado.Datos,
                enlaceEvento= enlaceEvento.Datos
            });
        } 
        [HttpPost] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarDescripcionEvento(DescripcionEventoVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    exito = false,
                    errores
                });
            }

            var resultado = await _eventoService.ActualizarDescripcionEvento(vm);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje ?? "Error al actualizar los datos generales del evento."
                });
            }
            if(resultado == null||resultado.Datos == null)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje =  "Error al actualizar los datos generales del evento."
                });
            }
            
            return Ok(new
            {
                exito = true,
                mensaje = "Descripcion del evento actualizada correctamente.",
                datos = resultado.Datos
            });
        
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarReglasIngreso(ReglasIngresoVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    exito = false,
                    errores
                });
            }

            var resultado = await _eventoService.ActualizarReglasIngresoEvento(vm);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje ?? "Error al actualizar las reglas de ingreso del evento."
                });
            }
            if(resultado == null||resultado.Datos == null)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje =  "Error al actualizar las reglas de ingreso del evento."
                });
            }
            
            return Ok(new
            {
                exito = true,
                mensaje = "Reglas de ingreso del evento actualizadas correctamente.",
                datos = resultado.Datos
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarAccesibilidad(AccesibilidadVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    exito = false,
                    errores
                });
            }

            var resultado = await _eventoService.ActualizarAccesibilidadEvento(vm);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje ?? "Error al actualizar la accesibilidad del evento."
                });
            }
            if(resultado == null||resultado.Datos == null)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje =  "Error al actualizar la accesibilidad del evento."
                });
            }
            
            return Ok(new
            {
                exito = true,
                mensaje = "Accesibilidad del evento actualizada correctamente.",
                datos = resultado.Datos
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarInformacionEntradas (InformacionEntradasVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    exito = false,
                    errores
                });
            }

            var resultado = await _eventoService.ActualizarInformacionEntradasEvento(vm);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje ?? "Error al actualizar la información de las entradas del evento."
                });
            }
            if(resultado == null||resultado.Datos == null)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje =  "Error al actualizar la información de las entradas del evento."
                });
            }
            
            return Ok(new
            {
                exito = true,
                mensaje = "Información de las entradas del evento actualizada correctamente.",
                datos = resultado.Datos
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarContactoEvento (ContactoEventoVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    exito = false,
                    errores
                });
            }

            var resultado = await _eventoService.ActualizarContactoEvento(vm);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje ?? "Error al actualizar la información de contacto del evento."
                });
            }
            if(resultado == null||resultado.Datos == null)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje =  "Error al actualizar la información de contacto del evento."
                });
            }
            
            return Ok(new
            {
                exito = true,
                mensaje = "Información de contacto del evento actualizada correctamente.",
                datos = resultado.Datos
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarUbicacionEvento (UbicacionVM vm)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    exito = false,
                    errores
                });
            }

            var resultado = await _eventoService.ActualizarUbicacionEvento(vm);

            if (!resultado.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje ?? "Error al actualizar la información de ubicación del evento."
                });
            }
            if(resultado == null||resultado.Datos == null)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje =  "Error al actualizar la información de ubicación del evento."
                });
            }
            
            return Ok(new
            {
                exito = true,
                mensaje = "Información de ubicación del evento actualizada correctamente.",
                datos = resultado.Datos
            });
        }
         [HttpPost]
        [ValidateAntiForgeryToken]
         [Authorize(Policy = "Administrador")]
        public async Task<IActionResult> ActualizarEstadoEvento (EventoModificarEstadoVM vm)
        {
            
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value!.Errors.Any())
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return BadRequest(new
                {
                    exito = false,
                    errores
                });
            }
 
            var result = await _eventoService.ActualizarEstadoEvento(vm);
            if (!result.Exito)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = result.Mensaje ?? "Error Estado del evento."
                });
            }
               return Ok(new
            {
                exito = true,
                mensaje = "Estado del evento actualizada correctamente.",
                
            });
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
        [HttpGet]
        public async Task<IActionResult> Publicar(int idEvento)
        {
            var resultado = await _eventoService.PublicarEvento(idEvento);

            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje ?? "Ocurrió un error al publicar el evento.";
                return RedirectToAction(nameof(Preview), new { id = idEvento });
            }

            TempData["Success"] = resultado.Mensaje ?? "Evento publicado correctamente.";
            return RedirectToAction(nameof(Preview), new { id = idEvento });
        }
        [AllowAnonymous]
        [HttpGet("/" + Rutas.RUTA_EVENTOS + "/{slug}", Name = "EventoPublico")]
        public async Task<IActionResult> Ver(string slug)
        {
            var resultado = await _eventoService.ObtenerEventoPublico(slug);

            if (!resultado.Exito)
            {
                return NotFound();
            }

            return View(resultado.Datos);
        }
       
        private async Task CargarCombosAsync(
            int? idTipoEventoSeleccionado = null,
            string? provinciaSeleccionada = null,
            string? ciudadSeleccionada = null)
        {
            var tiposEventos = await _tipoEventoService.ObtenerTiposEvento();

            if (tiposEventos.Exito)
            {
                ViewBag.TiposEvento = new SelectList(
                    tiposEventos.Datos,
                    "idTipoEvento",
                    "nombre",
                    idTipoEventoSeleccionado);
            }

            var provincias = await _georefService.ObtenerProvinciasAsync();

            ViewBag.Provincias = new SelectList(
                provincias,
                "nombre",
                "nombre",
                provinciaSeleccionada);
            if (!string.IsNullOrWhiteSpace(provinciaSeleccionada))
            {
                var localidades = await _georefService.ObtenerLocalidadesAsync(
                    provinciaSeleccionada);

                ViewBag.Ciudades = new SelectList(
                    localidades,
                    "nombre",
                    "nombre",
                    ciudadSeleccionada);
            }
            else
            {
                ViewBag.Ciudades = Enumerable.Empty<SelectListItem>();
            }    
        }
        
        
    }
}