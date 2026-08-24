using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Services.Interfaces;

namespace InffoEventos.Controllers
{
    [Authorize(Policy = "Administrador")]
    public class EnviarNotificacionDenunciaController : Controller
    {
        private readonly IEnviarNotificacionDenunciaService _enviarNotificacionDenunciaService;

        public EnviarNotificacionDenunciaController(
            IEnviarNotificacionDenunciaService enviarNotificacionDenunciaService)
        {
            _enviarNotificacionDenunciaService = enviarNotificacionDenunciaService;
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NotificarDenunciante(int idDenuncia)
        {
            var resultado = await _enviarNotificacionDenunciaService.EnviarNotificacionDenuncianteAsync(idDenuncia);
            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction("Get", "Denuncia", new { idDenuncia });
            }
            TempData["Exito"] = resultado.Mensaje;
                return RedirectToAction("Get", "Denuncia", new { idDenuncia });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NotificarDenunciado(int idDenuncia)
        {
            var resultado = await _enviarNotificacionDenunciaService.EnviarNotificacionDenunciadoAsync(idDenuncia);
            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
                return RedirectToAction("Get", "Denuncia", new { idDenuncia });
            }
            TempData["Exito"] = resultado.Mensaje;
                return RedirectToAction("Get", "Denuncia", new { idDenuncia });
        }
    }
}