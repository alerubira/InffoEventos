using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class TipoEventoService : ITipoEventoService
    {
        private readonly ITipoEventoRepository _tipoEventoRepository;

        public TipoEventoService(ITipoEventoRepository tipoEventoRepository)
        {
            _tipoEventoRepository = tipoEventoRepository;
        }

        public async Task <ResultadoOperacion> CrearTipoEvento(TipoEvento model)
        {
            var tipoEvento = new TipoEvento
            {
                nombre = model.nombre
            };
            if(await _tipoEventoRepository.existeNombre(model.nombre))
            {
                return ResultadoOperacion.Fail( MensajesSistema.NombreExistente) ;
            }
            var resultado = await _tipoEventoRepository.CrearTipoEvento(tipoEvento);
                if (resultado == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion> EditarTipoEvento(TipoEvento model)
        {
            var tipoEventoExistente = await _tipoEventoRepository.ObtenerTipoEventoPorId(model.idTipoEvento);
            if (tipoEventoExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if (await _tipoEventoRepository.existeNombre(model.nombre) && tipoEventoExistente.nombre != model.nombre)
            {
                return ResultadoOperacion.Fail(MensajesSistema.NombreExistente);
            }

            tipoEventoExistente.nombre = model.nombre;

            var resultado = await _tipoEventoRepository.EditarTipoEvento(tipoEventoExistente);
            if (resultado == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
         public async Task<ResultadoOperacion> EliminarTipoEvento(int id)
        {
            var tipoEventoExistente = await _tipoEventoRepository.ObtenerTipoEventoPorId(id);
            if (tipoEventoExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            var resultado = await _tipoEventoRepository.EliminarTipoEvento(id);
            if (!resultado)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion<TipoEvento?>> ObtenerTipoEventoPorId(int id)
        {
            var tipoEvento = await _tipoEventoRepository.ObtenerTipoEventoPorId(id);
            if (tipoEvento == null)
            {
                return ResultadoOperacion<TipoEvento?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<TipoEvento?>.Ok(tipoEvento);
        }
        public async Task<ResultadoOperacion<List<TipoEvento>?>> ObtenerTiposEvento()
        {
            var tiposeventos = await _tipoEventoRepository.ObtenerTiposEvento();
            if (tiposeventos == null || tiposeventos.Count == 0)
            {
                return ResultadoOperacion<List<TipoEvento>?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<List<TipoEvento>?>.Ok(tiposeventos);
        }
      

    }
}
              