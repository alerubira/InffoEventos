using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Services.Interfaces;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class FacturacionController : Controller
    {
        private readonly IFacturacionService _facturacionService;

        public FacturacionController(
            IFacturacionService facturacionService)
        {
            _facturacionService = facturacionService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SolicitarDatosFacturaPagoEvento(int idPago)
        {
            var resultado = await _facturacionService
                .SolicitarDatosFacturaPagoEventoAsync(idPago);

            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction("Get", "PagoEvento", new { idPago = idPago });
            }

            TempData["Exito"] = "La solicitud de datos para facturación fue enviada correctamente.";

            return RedirectToAction("Get", "PagoEvento", new { idPago = idPago });
        }
    }
}