using InffoEventos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class VencimientoEventoTestController : Controller
    {
        private readonly IVencimientoEventoService _vencimientoEventoService;

        public VencimientoEventoTestController(
            IVencimientoEventoService vencimientoEventoService)
        {
            _vencimientoEventoService = vencimientoEventoService;
        }

        [HttpGet]
        public async Task<IActionResult> Verificar()
        {
            var resultado =
                await _vencimientoEventoService.VerificarEventosVencidosAsync();

            if (!resultado.Exito)
            {
                return Content(
                    $"ERROR: {resultado.Mensaje}",
                    "text/plain");
            }

            return Content(
                $"OK: {resultado.Mensaje}",
                "text/plain");
        }
    }
}