using InffoEventos.DTOs;
using InffoEventos.Hubs;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Repositories.Interfaces;
using InffoEventos.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace InffoEventos.Services
{
    public class EnviarNotificacionSuscriptoresService : IEnviarNotificacionSuscriptoresService
    {
        private readonly ISuscripcionEventoRepository _suscripcionRepository;
        private readonly IEmailService _emailService;
        private readonly IHubContext<NotificacionHub> _hubContext;

        public EnviarNotificacionSuscriptoresService(
            ISuscripcionEventoRepository suscripcionRepository,
            IEmailService emailService,
            IHubContext<NotificacionHub> hubContext)
        {
            _suscripcionRepository = suscripcionRepository;
            _emailService = emailService;
            _hubContext = hubContext;
        }

        public async Task<ResultadoOperacion> EnviarAsync(Evento evento, Notificacion notificacion)
        {
            try
            {
                var emails = await _suscripcionRepository
                    .ObtenerEmailsPorEventoAsync(evento.idEvento);

                foreach (var email in emails)
                {
                    await _emailService.EnviarEmailAsync(
                        email,
                        $"Nueva notificación: {evento.titulo}",
                        ConstruirCuerpoEmail(evento, notificacion));
                }

                await _hubContext.Clients
                    .Group(NotificacionHub.ObtenerGrupoEvento(evento.idEvento))
                    .SendAsync("RecibirNotificacion", new NotificacionTiempoRealDTO
                    {
                        Mensaje = notificacion.mensaje,
                        Fecha = notificacion.fecha
                    });
                return ResultadoOperacion.Ok(MensajesSistema.EXITO);
            }
            catch (Exception)
            {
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
