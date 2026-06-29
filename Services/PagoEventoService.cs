using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.DTOs;
using InffoEventos.Enums;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class PagoEventoService : IPagoEventoService
    {
        private readonly IPagoEventoRepository _pagoEventoRepository;
        private readonly IPromocionRepository _promocionRepository;

        public PagoEventoService(IPagoEventoRepository pagoEventoRepository,
        IPromocionRepository promocionRepository)
        {
            _pagoEventoRepository = pagoEventoRepository;
            _promocionRepository = promocionRepository;
        }
        public async Task <ResultadoOperacion> CrearPagoEvento(PagoEvento model)
        {
            //hacer todas las verificaciones y la transaccion para modificar el estado del evento
            var resultado = await _pagoEventoRepository.CrearPagoEvento(model);
                if (resultado == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
    }
}