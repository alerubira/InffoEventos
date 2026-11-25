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
            <!DOCTYPE html>
            <html lang=""es"">
            <head>
                <meta charset=""UTF-8"">
                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
            </head>
            <body style=""margin:0; padding:0; background-color:#eef1f5; font-family:Arial,Helvetica,sans-serif;"">

                <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" 
                    style=""background-color:#eef1f5; padding:30px 15px;"">
                    <tr>
                        <td align=""center"">

                            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0""
                                style=""max-width:560px; background-color:#ffffff; border-radius:12px; overflow:hidden;"">

                                <!-- Encabezado -->
                                <tr>
                                    <td align=""center"" 
                                        style=""background-color:#263d70; padding:28px 20px;"">

                                        <h1 style=""margin:0; color:#ffffff; font-size:26px;"">
                                            InffoEventos
                                        </h1>

                                        <p style=""margin:8px 0 0; color:#dce5ff; font-size:13px;"">
                                            Toda la información de los eventos, en un solo lugar.
                                        </p>

                                    </td>
                                </tr>

                                <!-- Contenido -->
                                <tr>
                                    <td style=""padding:30px 28px;"">

                                        <p style=""margin:0 0 15px; color:#315b9a; 
                                                font-size:12px; font-weight:bold; letter-spacing:1px;"">
                                            NOVEDAD DEL EVENTO
                                        </p>

                                        <h2 style=""margin:0 0 15px; color:#263d70; font-size:24px;"">
                                            ¡Hay novedades!
                                        </h2>

                                        <p style=""margin:0 0 22px; color:#475569; 
                                                font-size:15px; line-height:1.6;"">
                                            El organizador de <strong>{titulo}</strong> 
                                            publicó una nueva actualización.
                                        </p>

                                        <!-- Mensaje -->
                                        <table width=""100%"" cellpadding=""0"" cellspacing=""0""
                                            style=""background-color:#f3f5f9; border-radius:8px;"">
                                            <tr>
                                                <td style=""padding:20px;"">

                                                    <p style=""margin:0 0 12px; color:#263d70; 
                                                            font-size:15px; font-weight:bold;"">
                                                        Mensaje del organizador
                                                    </p>

                                                    <p style=""margin:0; color:#475569; 
                                                            font-size:14px; line-height:1.7; white-space:pre-line;"">
                                                        {mensaje}
                                                    </p>

                                                </td>
                                            </tr>
                                        </table>

                                        <p style=""margin:22px 0 0; color:#64748b; font-size:12px;"">
                                            Fecha de publicación:
                                            {notificacion.fecha:dd/MM/yyyy HH:mm}
                                        </p>

                                        <p style=""margin:15px 0 0; color:#64748b; 
                                                font-size:12px; line-height:1.6;"">
                                            Te enviamos este correo porque estás interesado
                                            en este evento.
                                        </p>

                                    </td>
                                </tr>

                                <!-- Pie -->
                                <tr>
                                    <td align=""center"" 
                                        style=""background-color:#f3f5f9; padding:20px;"">

                                        <p style=""margin:0; color:#64748b; font-size:12px;"">
                                            © {DateTime.Now.Year} InffoEventos.
                                            Todos los derechos reservados.
                                        </p>

                                    </td>
                                </tr>

                            </table>

                        </td>
                    </tr>
                </table>

            </body>
            </html>";
        }

    }
}
