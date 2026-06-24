using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class TipoPagoEventoService : ITipoPagoEventoService
    {
        private readonly ITipoPagoEventoRepository _tipoPagoEventoRepository;

        public TipoPagoEventoService(ITipoPagoEventoRepository tipoPagoEventoRepository)
        {
            _tipoPagoEventoRepository = tipoPagoEventoRepository;
        }

        public async Task <ResultadoOperacion> CrearTipoPagoEvento(TipoPagoEvento model)
        {
           
            if(await _tipoPagoEventoRepository.existeCantidadMeses(model.CantidadMeses))
            {
                return ResultadoOperacion.Fail( MensajesSistema.CantidadExistente) ;
            }
            var resultado = await _tipoPagoEventoRepository.CrearTipoPagoEvento(model);
                if (resultado == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion> EditarTipoPagoEvento(TipoPagoEvento model)
        {
            var tipoPagoEventoExistente = await _tipoPagoEventoRepository.ObtenerTipoPagoEventoPorId(model.Id);
            if (tipoPagoEventoExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if (await _tipoPagoEventoRepository.existeCantidadMeses(model.CantidadMeses) && tipoPagoEventoExistente.CantidadMeses != model.CantidadMeses)
            {
                return ResultadoOperacion.Fail(MensajesSistema.CantidadExistente);
            }

            tipoPagoEventoExistente.CantidadMeses = model.CantidadMeses;
            tipoPagoEventoExistente.Precio = model.Precio;
            tipoPagoEventoExistente.Activo = model.Activo;

            var resultado = await _tipoPagoEventoRepository.EditarTipoPagoEvento(tipoPagoEventoExistente);
            if (resultado == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
         public async Task<ResultadoOperacion> EliminarTipoPagoEvento(int id)
        {
            var tipoPagoEventoExistente = await _tipoPagoEventoRepository.ObtenerTipoPagoEventoPorId(id);
            if (tipoPagoEventoExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            var resultado = await _tipoPagoEventoRepository.EliminarTipoPagoEvento(id);
            if (!resultado)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion<TipoPagoEvento?>> ObtenerTipoPagoEventoPorId(int id)
        {
            var tipoPagoEvento = await _tipoPagoEventoRepository.ObtenerTipoPagoEventoPorId(id);
            if (tipoPagoEvento == null)
            {
                return ResultadoOperacion<TipoPagoEvento?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<TipoPagoEvento?>.Ok(tipoPagoEvento);
        }
          public async Task<ResultadoOperacion<List<TipoPagoEvento>>> ObtenerTiposPagoEvento()
        {
            var tiposPagoEvento = await _tipoPagoEventoRepository.ObtenerTiposPagoEvento();
              if (tiposPagoEvento.Count == 0)
                {
                    return ResultadoOperacion<List<TipoPagoEvento>>.Fail(MensajesSistema.ObjetoNoEncontrado);
                }

            return ResultadoOperacion<List<TipoPagoEvento>>.Ok(tiposPagoEvento);
        }
      

    }
}
              