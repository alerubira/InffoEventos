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

namespace InffoEventos.Controllers.Api
{
     [Authorize(Policy = "OrganizadorOAdministrador")]
      [ApiController]
    [Route("Api/[controller]/[action]")]
    public class PromocionController : ControllerBase
    {
        private readonly IPromocionService _promocionService;
              public PromocionController(
          
            IPromocionService promocionService)
        {
            _promocionService = promocionService;
        }
        [HttpPost]
        public async Task<IActionResult> BuscarPromocionAplicada([FromBody] BuscarPromocionDTO dto)
        {
            var resultado = await _promocionService.ObtenerPromocionAplicada(dto);

            if (!resultado.Exito)
            {
                return Ok(new
                {
                    exito = false,
                    mensaje = resultado.Mensaje
                });
            }

            return Ok(resultado.Datos);
        }

    }
}