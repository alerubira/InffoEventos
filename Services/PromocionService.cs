using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class PromocionService : IPromocionService
    {
        private readonly IPromocionRepository _promocionRepository;

        public PromocionService(IPromocionRepository promocionRepository)
        {
            _promocionRepository = promocionRepository;
        }
      
        public async Task <ResultadoOperacion> CrearPromocion(Promocion model)
        {
            if(await _promocionRepository.existeCodigo(model.Codigo))
            {
                return ResultadoOperacion.Fail( MensajesSistema.NombreExistente) ;
            }
             if (model.FechaFin <= model.FechaInicio)
                 return ResultadoOperacion.Fail("La fecha de fin debe ser posterior a la fecha de inicio.");

            if (model.PorcentajeDescuento < 0 || model.PorcentajeDescuento > 100)
                return ResultadoOperacion.Fail("El porcentaje debe estar entre 0 y 100.");
             // Valores controlados por el sistema
            model.FechaCreacion = DateTime.UtcNow;
            model.CantidadUsos = 0;

            var resultado = await _promocionRepository.CrearPromocion(model);
                if (resultado == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
          public async Task<ResultadoOperacion<Promocion?>> ObtenerPromocionPorId(int id)
        {
           var promocion = await _promocionRepository.ObtenerPromocionPorId(id);
            if (promocion == null)
            {
                return ResultadoOperacion<Promocion?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<Promocion?>.Ok(promocion);
        }
        public async Task<ResultadoOperacion> EditarPromocion(Promocion model)
        { 
                if (model.FechaFin <= model.FechaInicio)
                    return ResultadoOperacion.Fail("La fecha de fin debe ser posterior a la fecha de inicio.");
    
                if (model.PorcentajeDescuento < 0 || model.PorcentajeDescuento > 100)
                    return ResultadoOperacion.Fail("El porcentaje debe estar entre 0 y 100.");
                
                var promocionExistente = await _promocionRepository.ObtenerPromocionPorId(model.IdPromocion);
                if (promocionExistente == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
                }
                if (promocionExistente.Codigo != model.Codigo && await _promocionRepository.existeCodigo(model.Codigo))
                {
                    return ResultadoOperacion.Fail(MensajesSistema.NombreExistente) ;
                }
    
                var resultado = await _promocionRepository.EditarPromocion(model);
                if (resultado == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }
    
                return ResultadoOperacion.Ok(
                    MensajesSistema.EXITO
                );
            
        }
        public async Task<ResultadoOperacion> EliminarPromocion(int id)
        {
            var resultado = await _promocionRepository.EliminarPromocion(id);
            if (!resultado)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            }
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion<List<Promocion>>> ObtenerPromociones()
        {
            var promociones = await _promocionRepository.ObtenerPromociones();
              if (promociones.Count == 0)
                {
                    return ResultadoOperacion<List<Promocion>>.Fail(MensajesSistema.ObjetoNoEncontrado);
                }

            return ResultadoOperacion<List<Promocion>>.Ok(promociones);
        }
      
      

    }
}
              