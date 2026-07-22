using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class TipoPagoAuspicianteService : ITipoPagoAuspicianteService
    {
        private readonly ITipoPagoAuspicianteRepository _tipoPagoAuspicianteRepository;

        public TipoPagoAuspicianteService(ITipoPagoAuspicianteRepository tipoPagoAuspicianteRepository)
        {
            _tipoPagoAuspicianteRepository = tipoPagoAuspicianteRepository;
        }

        public async Task <ResultadoOperacion> CrearTipoPagoAuspiciante(TipoPagoAuspiciante model)
        {
           
            if(await _tipoPagoAuspicianteRepository.existeCantidadAuspiciantes(model.CantidadAuspiciantes))
            {
                return ResultadoOperacion.Fail( MensajesSistema.CantidadExistente) ;
            }
            var resultado = await _tipoPagoAuspicianteRepository.CrearTipoPagoAuspiciante(model);
                if (resultado == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion> EditarTipoPagoAuspiciante(TipoPagoAuspiciante model)
        {
            var tipoPagoAuspicianteExistente = await _tipoPagoAuspicianteRepository.ObtenerTipoPagoAuspiciantePorId(model.Id);
            if (tipoPagoAuspicianteExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if (await _tipoPagoAuspicianteRepository.existeCantidadAuspiciantes(model.CantidadAuspiciantes) && tipoPagoAuspicianteExistente.CantidadAuspiciantes != model.CantidadAuspiciantes)
            {
                return ResultadoOperacion.Fail(MensajesSistema.CantidadExistente);
            }

            tipoPagoAuspicianteExistente.CantidadAuspiciantes = model.CantidadAuspiciantes;
            tipoPagoAuspicianteExistente.Precio = model.Precio;
            tipoPagoAuspicianteExistente.Activo = model.Activo;

            var resultado = await _tipoPagoAuspicianteRepository.EditarTipoPagoAuspiciante(tipoPagoAuspicianteExistente);
            if (resultado == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
         public async Task<ResultadoOperacion> EliminarTipoPagoAuspiciante(int id)
        {
            var tipoPagoAuspicianteExistente = await _tipoPagoAuspicianteRepository.ObtenerTipoPagoAuspiciantePorId(id);
            if (tipoPagoAuspicianteExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            var resultado = await _tipoPagoAuspicianteRepository.EliminarTipoPagoAuspiciante(id);
            if (!resultado)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion<TipoPagoAuspiciante?>> ObtenerTipoPagoAuspiciantePorId(int id)
        {
            var tipoPagoAuspiciante = await _tipoPagoAuspicianteRepository.ObtenerTipoPagoAuspiciantePorId(id);
            if (tipoPagoAuspiciante == null)
            {
                return ResultadoOperacion<TipoPagoAuspiciante?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<TipoPagoAuspiciante?>.Ok(tipoPagoAuspiciante);
        }
          public async Task<ResultadoOperacion<List<TipoPagoAuspiciante>>> ObtenerTiposPagoAuspiciante()
        {
            var tiposPagoAuspiciante = await _tipoPagoAuspicianteRepository.ObtenerTiposPagoAuspiciante();

            return ResultadoOperacion<List<TipoPagoAuspiciante>>.Ok(tiposPagoAuspiciante);
        }
      

    }
}
              