using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class TipoDenunciaService : ITipoDenunciaService
    {
        private readonly ITipoDenunciaRepository _tipoDenunciaRepository;

        public TipoDenunciaService(ITipoDenunciaRepository tipoDenunciaRepository)
        {
            _tipoDenunciaRepository = tipoDenunciaRepository;
        }

        public async Task <ResultadoOperacion> CrearTipoDenuncia(TipoDenuncia model)
        {
            var tipoDenuncia = new TipoDenuncia
            {
                nombre = model.nombre
            };
            if(await _tipoDenunciaRepository.existeNombre(model.nombre))
            {
                return ResultadoOperacion.Fail( MensajesSistema.NombreExistente) ;
            }
            var resultado = await _tipoDenunciaRepository.CrearTipoDenuncia(tipoDenuncia);
                if (resultado == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion> EditarTipoDenuncia(TipoDenuncia model)
        {
            var tipoDenunciaExistente = await _tipoDenunciaRepository.ObtenerTipoDenunciaPorId(model.idTipoDenuncia);
            if (tipoDenunciaExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
           if (await _tipoDenunciaRepository.ExisteNombreExceptoId(
                model.nombre,
                model.idTipoDenuncia))
                {
                    return ResultadoOperacion.Fail(MensajesSistema.NombreExistente);
                }

            tipoDenunciaExistente.nombre = model.nombre;

            var resultado = await _tipoDenunciaRepository.EditarTipoDenuncia(tipoDenunciaExistente);
            if (resultado == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
         public async Task<ResultadoOperacion> EliminarTipoDenuncia(int id)
        {
            var tipoDenunciaExistente = await _tipoDenunciaRepository.ObtenerTipoDenunciaPorId(id);
            if (tipoDenunciaExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            var resultado = await _tipoDenunciaRepository.EliminarTipoDenuncia(id);
            if (!resultado)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion<TipoDenuncia?>> ObtenerTipoDenunciaPorId(int id)
        {
            var tipoDenuncia = await _tipoDenunciaRepository.ObtenerTipoDenunciaPorId(id);
            if (tipoDenuncia == null)
            {
                return ResultadoOperacion<TipoDenuncia?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<TipoDenuncia?>.Ok(tipoDenuncia);
        }
        public async Task<ResultadoOperacion<List<TipoDenuncia>?>> ObtenerTiposDenuncia()
        {
            var tiposdenuncias = await _tipoDenunciaRepository.ObtenerTiposDenuncia();
            if (tiposdenuncias == null || tiposdenuncias.Count == 0)
            {
                return ResultadoOperacion<List<TipoDenuncia>?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<List<TipoDenuncia>?>.Ok(tiposdenuncias);
        }
      

    }
}
              