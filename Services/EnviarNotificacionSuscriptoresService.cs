using InffoEventos.DTOs;
using InffoEventos.Hubs;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Repositories.Interfaces;
using InffoEventos.Services.Interfaces;
using InffoEventos.Enums;
using Microsoft.AspNetCore.SignalR;

namespace InffoEventos.Services
{
    public class EnviarNotificacionSuscriptoresService : IEnviarNotificacionSuscriptoresService
    {
        private readonly ISuscripcionEventoRepository _suscripcionRepository;
        private readonly IEmailService _emailService;
        private readonly IHubContext<NotificacionHub> _hubContext;
        private readonly IWebPushService _webPushService;
        private readonly ILogger<WebPushService> _logger;

        public EnviarNotificacionSuscriptoresService(
            ISuscripcionEventoRepository suscripcionRepository,
            IEmailService emailService,
            IHubContext<NotificacionHub> hubContext,
            IWebPushService webPushService,
            ILogger<WebPushService> logger)
        {
            _suscripcionRepository = suscripcionRepository;
            _emailService = emailService;
            _hubContext = hubContext;
            _webPushService = webPushService;
            _logger = logger;
        }

        public async Task<ResultadoOperacion> EnviarAsync(Evento evento, 
        Notificacion notificacion,
        SituacionNotificacion situacion)
        {
            try
            {
                string titulo = situacion switch
                {
                    SituacionNotificacion.Crear => $"Nueva notificación: {evento.titulo}",
                    SituacionNotificacion.Editar => $"Corrección: {evento.titulo}",
                    SituacionNotificacion.Eliminar => $"Notificación eliminada: {evento.titulo}",
                    _ => $"Notificación: {evento.titulo}"
                };
                var emails = await _suscripcionRepository
                    .ObtenerEmailsPorEventoAsync(evento.idEvento);

                foreach (var email in emails)
                {
                    await _emailService.EnviarEmailAsync(
                        email,
                        titulo,
                        ConstruirCuerpoEmail(evento, notificacion));
                }

                await _hubContext.Clients
                    .Group(NotificacionHub.ObtenerGrupoEvento(evento.idEvento))
                    .SendAsync("RecibirNotificacion", new NotificacionTiempoRealDTO
                    {
                        Titulo = titulo,
                        Mensaje = notificacion.mensaje,
                        Fecha = notificacion.fecha
                    });
                 var resultadoPush = await _webPushService
                        .EnviarAsync(evento, notificacion,titulo);  

                    if (!resultadoPush.Exito)
                    {
                        _logger.LogWarning(
                            "No se pudieron enviar las notificaciones Web Push " +
                            "para el evento {IdEvento}. Motivo: {Mensaje}",
                            evento.idEvento,
                            resultadoPush.Mensaje);
                    }   
                return ResultadoOperacion.Ok(MensajesSistema.EXITO);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                                ex,
                                "Error al distribuir la notificación del evento {IdEvento}.",
                                evento.idEvento);
                return ResultadoOperacion.Fail(
                    "No se pudo distribuir la notificación a los suscriptores.");
            }
        }

        private static string ConstruirCuerpoEmail(Evento evento, Notificacion notificacion)
        {
            var titulo = System.Net.WebUtility.HtmlEncode(evento.titulo);
            var mensaje = System.Net.WebUtility.HtmlEncode(notificacion.mensaje);

            return $@"
            <h2>Nueva notificación del evento</h2>
            <p>El organizador de <strong>{titulo}</strong> publicó una novedad:</p>
            <p>{mensaje}</p>
            <p><small>Fecha: {notificacion.fecha:dd/MM/yyyy HH:mm}</small></p>";
        }
    }
}
