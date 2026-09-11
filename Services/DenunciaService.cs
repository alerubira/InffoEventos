using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.DTOs;
using InffoEventos.Enums;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using InffoEventos.ViewModels;

namespace InffoEventos.Services
{
    public class DenunciaService : IDenunciaService
    {
        private readonly IDenunciaRepository _denunciaRepository;
        

        public DenunciaService(IDenunciaRepository denunciaRepository)
        {
            _denunciaRepository = denunciaRepository;
        }
        public async Task<ResultadoOperacion<List<Denuncia>>> ObtenerDenuncias(bool? activa)
        {
            List<Denuncia>? denuncias;
            if (activa.HasValue)
            {
                denuncias = activa.Value ? await _denunciaRepository.ObtenerDenunciasActivas() 
                                         : await _denunciaRepository.ObtenerDenunciasInactivas();
            }
            else
            {
                denuncias = await _denunciaRepository.ObtenerDenuncias();
            }

            if (denuncias == null||denuncias.Count == 0)
                return ResultadoOperacion<List<Denuncia>>.Fail(MensajesSistema.ObjetoNoEncontrado);
            
            return ResultadoOperacion<List<Denuncia>>.Ok(denuncias);
        }
        public async Task<ResultadoOperacion<Denuncia?>> ObtenerDenunciaPorId(int id)
        {
            var denuncia = await _denunciaRepository.ObtenerDenunciaPorId(id);
            if (denuncia == null)
                return ResultadoOperacion<Denuncia?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            
            return ResultadoOperacion<Denuncia?>.Ok(denuncia);
        }
        public async Task<ResultadoOperacion> EditarDenuncia(int idDenuncia)
        {
            var denunciaExistente = await _denunciaRepository.ObtenerDenunciaPorId(idDenuncia);
            if (denunciaExistente == null)
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);

           
            denunciaExistente.activa = false; // Marcar la denuncia como inactiva

            var result = await _denunciaRepository.EditarDenuncia(denunciaExistente);
            if(result == null)
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion> CrearDenuncia(CrearDenunciaVM ViewModel)
        {
            var denuncia = new Denuncia
            {
                idEvento = ViewModel.idEvento,
                idTipoDenuncia = ViewModel.idTipoDenuncia,
                emailDenunciante = ViewModel.emailDenunciante,
                descripcion = ViewModel.descripcion,
                fecha = DateTime.Now,
                activa = true // Establecer la denuncia como activa al crearla
            };

            var result = await _denunciaRepository.CrearDenuncia(denuncia);
            if(result == null)
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        
    }
}
            