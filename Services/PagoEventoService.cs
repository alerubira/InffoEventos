using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class PagoEventoService : IPagoEventoService
    {
        private readonly IPagoEventoRepository _pagoEventoRepository;

        public PagoEventoService(IPagoEventoRepository pagoEventoRepository)
        {
            _pagoEventoRepository = pagoEventoRepository;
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