using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class RolService : IRolService
    {
        private readonly IRolRepository _rolRepository;

        public RolService(IRolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }
      
        public async Task <ResultadoOperacion> CrearRol(Rol model)
        {
            var rol = new Rol
            {
                nombre = model.nombre
            };
            if(await _rolRepository.existeNombre(model.nombre))
            {
                return ResultadoOperacion.Fail( MensajesSistema.NombreExistente) ;
            }
            var resultado = await _rolRepository.CrearRol(rol);
                if (resultado == null)
                {
                    return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
                }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion> EditarRol(Rol model)
        {
            var rolExistente = await _rolRepository.ObtenerRolPorId(model.idRol);
            if (rolExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if (await _rolRepository.existeNombre(model.nombre) && rolExistente.nombre != model.nombre)
            {
                return ResultadoOperacion.Fail(MensajesSistema.NombreExistente);
            }

            rolExistente.nombre = model.nombre;

            var resultado = await _rolRepository.EditarRol(rolExistente);
            if (resultado == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
         public async Task<ResultadoOperacion> EliminarRol(int id)
        {
            var rolExistente = await _rolRepository.ObtenerRolPorId(id);
            if (rolExistente == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            var resultado = await _rolRepository.EliminarRol(id);
            if (!resultado)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            }

             return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }
        public async Task<ResultadoOperacion<Rol?>> ObtenerRolPorId(int id)
        {
            var rol = await _rolRepository.ObtenerRolPorId(id);
            if (rol == null)
            {
                return ResultadoOperacion<Rol?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<Rol?>.Ok(rol);
        }
      

    }
}
              