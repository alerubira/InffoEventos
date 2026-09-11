using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.ViewModels;
using InffoEventos.Constants;
using InffoEventos.Services.Interfaces;
using InffoEventos.Enums;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
    public class NotificacionService : INotificacionService
    {
        private readonly INotificacionRepository _notificacionRepository;
        private readonly IUsuarioActualService _usuarioActual;
        private readonly  IEventoRepository _eventoRepository;
        private readonly IEnviarNotificacionSuscriptoresService _enviarNotificacionSuscriptores;

        public NotificacionService(INotificacionRepository notificacionRepository,
        IUsuarioActualService usuarioActualService,
        IEventoRepository eventoRepository,
        IEnviarNotificacionSuscriptoresService enviarNotificacionSuscriptores)
        {
            _notificacionRepository = notificacionRepository;
            _usuarioActual = usuarioActualService;
            _eventoRepository = eventoRepository;
            _enviarNotificacionSuscriptores = enviarNotificacionSuscriptores;
        }
        public async Task<ResultadoOperacion<Notificacion>> CrearNotificacion(Notificacion model)
        {
            var autorizado= await ValidarNotificacion(model.idEvento);
            if (!autorizado.Exito)
                 return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.NoAutorizado);
            model.fecha = DateTime.Now;     
            var result = await _notificacionRepository.CrearNotificacion(model);
            if(result == null)
                return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.ErrorAlGuardar);

            var envio = await _enviarNotificacionSuscriptores
                .EnviarAsync(autorizado.Datos!, model,SituacionNotificacion.Crear);

            if (!envio.Exito)
            {
                return ResultadoOperacion<Notificacion>.Ok(
                    model,
                    "Notificación creada, pero " + envio.Mensaje);
            }

            return ResultadoOperacion<Notificacion>.Ok(
                model,
                "Notificación creada y enviada a los suscriptores.");
        }
        public async Task<ResultadoOperacion<Notificacion>> ModificarNotificacion(Notificacion model)
        {
             var autorizado= await ValidarNotificacion(model.idEvento);
            if (!autorizado.Exito)
                 return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.NoAutorizado);
            var result = await _notificacionRepository.EditarNotificacion(model);
            if(result == null)
                return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.ErrorAlGuardar);
            var envio = await _enviarNotificacionSuscriptores
                .EnviarAsync(autorizado.Datos!, model,SituacionNotificacion.Editar);

            if (!envio.Exito)
            {
                return ResultadoOperacion<Notificacion>.Ok(
                    model,
                    "Notificación editada, pero " + envio.Mensaje);
            }
    
            return ResultadoOperacion<Notificacion>.Ok(model,MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion> EliminarNotificacion(int idNotificacion)
        {
            var notificacion = await _notificacionRepository.ObtenerNotificacionPorId(idNotificacion);
            if(notificacion == null)
                return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.ObjetoNoEncontrado);
              var autorizado= await ValidarNotificacion(notificacion.idEvento);
            if (!autorizado.Exito)
                 return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.NoAutorizado);

            var result = await _notificacionRepository.EliminarNotificacion(idNotificacion);
            if(!result)
                return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.ErrorAlGuardar);
             var envio = await _enviarNotificacionSuscriptores
                .EnviarAsync(autorizado.Datos!, notificacion,SituacionNotificacion.Eliminar);

            if (!envio.Exito)
            {
                return ResultadoOperacion<Notificacion>.Ok(
                    notificacion,
                    "Notificación eliminada, pero " + envio.Mensaje);
            }
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        
        }
        public async Task<ResultadoOperacion<NotificacionesEventoVM>> ObtenerNotificacionesPorEvento(int idEvento)
        {
             var autorizado= await ValidarNotificacion(idEvento);
            if (!autorizado.Exito||autorizado.Datos==null)
                 return ResultadoOperacion<NotificacionesEventoVM>.Fail(MensajesSistema.NoAutorizado);
            var notificaciones = await _notificacionRepository.ObtenerNotificacionesPorEvento(idEvento);
            if(notificaciones == null)
                return ResultadoOperacion<NotificacionesEventoVM>.Fail(MensajesSistema.ObjetoNoEncontrado);
            var vm = new NotificacionesEventoVM
                {
                    idEvento = idEvento,
                    nombreEvento =autorizado.Datos.titulo,
                    Notificaciones = notificaciones
                };
            return ResultadoOperacion<NotificacionesEventoVM>.Ok(vm);
        }
        public async Task<ResultadoOperacion<Notificacion>> ObtenerNotificacionPorId(int idNotificacion)
        {
             var notificacion = await _notificacionRepository.ObtenerNotificacionPorId(idNotificacion);
            if(notificacion == null)
                return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.ObjetoNoEncontrado);
              var autorizado= await ValidarNotificacion(notificacion.idEvento);
            if (!autorizado.Exito)
                 return ResultadoOperacion<Notificacion>.Fail(MensajesSistema.NoAutorizado);
           
            return ResultadoOperacion<Notificacion>.Ok(notificacion);
        }
         private async Task<ResultadoOperacion<Evento>> ValidarNotificacion(int idEvento)
        {
             Evento? evento = await _eventoRepository.ObtenerEventoCompleto(idEvento);
            if (evento == null )
            {
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if( evento.estadoEvento != EstadoEvento.Publicado)
            {
                return ResultadoOperacion<Evento>.Fail("El Estado Actual de su Evento le impide Esta tarea");
            }

            if (evento.idUsuario != _usuarioActual.IdUsuario)
            {
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.NoAutorizado);
            }
            return ResultadoOperacion<Evento>.Ok(evento);

        }
    }
}
