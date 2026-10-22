using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using InffoEventos.Services.Interfaces;
using InffoEventos.Constants;
using InffoEventos.DTOs;
using System.Text.Json;
using WebPush;
using System.Net;

namespace InffoEventos.Services
{
    public class WebPushService : IWebPushService
    {
        private readonly ISuscripcionEventoRepository _suscripcionEventoRepository;
        private readonly IEventoUrlService _eventoUrlService;

        private readonly IConfiguration _configuration;
        private readonly ILogger<WebPushService> _logger;

        public WebPushService(
            ISuscripcionEventoRepository suscripcionEventoRepository,
            IEventoUrlService eventoUrlService,
            IConfiguration configuration,
            ILogger<WebPushService> logger)
        {
            _suscripcionEventoRepository = suscripcionEventoRepository;
            _eventoUrlService = eventoUrlService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ResultadoOperacion> EnviarAsync(
            Evento evento,
            Notificacion notificacion,
            string titulo)
        {
            try
            {
                string url = $"/{Rutas.RUTA_EVENTOS}";

                var urlResult = _eventoUrlService
                    .GenerarEnlaceEvento(evento.slug);

                if (urlResult.Exito && !string.IsNullOrEmpty(urlResult.Datos))
                {
                    url = urlResult.Datos;
                }

                var notificacionPush = new NotificacionWebPushDTO
                {
                    Titulo = titulo,
                    Mensaje = notificacion.mensaje,
                    Fecha = notificacion.fecha,
                    Imagen = evento.imagenPrincipal,
                    Url = url
                };

                var suscripciones = await _suscripcionEventoRepository
                    .ObtenerSuscripcionesPushPorEventoAsync(evento.idEvento);

                var subject = _configuration["Vapid:Subject"];
                var publicKey = _configuration["Vapid:PublicKey"];
                var privateKey = _configuration["Vapid:PrivateKey"];

                var vapidDetails = new VapidDetails(
                    subject,
                    publicKey,
                    privateKey);

                var webPushClient = new WebPushClient();

                var payload = JsonSerializer.Serialize(notificacionPush);

                foreach (var suscripcion in suscripciones)
            {
                var pushSubscription = new PushSubscription
                {
                    Endpoint = suscripcion.endpoint,
                    P256DH = suscripcion.p256dh,
                    Auth = suscripcion.auth
                };

                try
                {
                    await webPushClient.SendNotificationAsync(
                        pushSubscription,
                        payload,
                        vapidDetails);
                }
                catch (WebPushException ex)
                    when (ex.StatusCode == HttpStatusCode.Gone ||
                        ex.StatusCode == HttpStatusCode.NotFound)
                {
                    _logger.LogWarning(
                        "La suscripción Push {IdSuscripcionPush} dejó de ser válida. " +
                        "Se eliminará de la base de datos.",
                        suscripcion.idSuscripcionPush);

                    await _suscripcionEventoRepository
                        .EliminarSuscripcionPushAsync(
                            suscripcion.idSuscripcionPush);
                }
            }

                return ResultadoOperacion.Ok(MensajesSistema.EXITO);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "No se pudieron enviar las notificaciones Web Push para el evento {IdEvento}.",
                    evento.idEvento);

                return ResultadoOperacion.Fail(
                    "No se pudieron enviar las notificaciones Web Push.");
            }
        }
    }
}