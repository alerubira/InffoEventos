using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Services.Interfaces;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class FacturacionController : Controller
    {
        private readonly IEnviarFacturaService _enviarFacturaService;

        public FacturacionController(
            IEnviarFacturaService enviarFacturaService)
        {
            _enviarFacturaService = enviarFacturaService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnviarFacturaPagoEvento(
            int idPago,
            IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                TempData["Error"] = "Debe adjuntar la factura.";
                return RedirectToAction("Get", "PagoEvento", new { idPago });
            }

            using var memoryStream = new MemoryStream();

            await archivo.CopyToAsync(memoryStream);

            byte[] archivoBytes = memoryStream.ToArray();

            var resultado = await _enviarFacturaService
                .EnviarFacturaPagoEventoAsync(
                    idPago,
                    archivoBytes,
                    archivo.FileName);

            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction("Get", "PagoEvento", new { idPago });
            }

            TempData["Exito"] = "La factura fue enviada correctamente.";

            return RedirectToAction("Get", "PagoEvento", new { idPago });
        }
         [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnviarFacturaPagoAuspiciante(
            int idPago,
            IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                TempData["Error"] = "Debe adjuntar la factura.";
                return RedirectToAction("Get", "PagoAuspiciante", new { idPago });
            }

            using var memoryStream = new MemoryStream();

            await archivo.CopyToAsync(memoryStream);

            byte[] archivoBytes = memoryStream.ToArray();

            var resultado = await _enviarFacturaService
                .EnviarFacturaPagoAuspicianteAsync(
                    idPago,
                    archivoBytes,
                    archivo.FileName);

            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction("Get", "PagoAuspiciante", new { idPago });
            }

            TempData["Exito"] = "La factura fue enviada correctamente.";

            return RedirectToAction("Get", "PagoAuspiciante", new { idPago });
        }
    }
}