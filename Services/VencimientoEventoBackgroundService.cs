using InffoEventos.Services.Interfaces;

namespace InffoEventos.Services
{
    public class VencimientoEventoBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<VencimientoEventoBackgroundService> _logger;

        public VencimientoEventoBackgroundService(
            IServiceScopeFactory serviceScopeFactory,
            ILogger<VencimientoEventoBackgroundService> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Servicio automático de vencimiento de eventos iniciado.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var ahora = DateTime.Now;

                    var proximaEjecucion = ahora.Date
                        .AddDays(1)
                        .AddMinutes(5);

                    var tiempoEspera = proximaEjecucion - ahora;

                    _logger.LogInformation(
                        "Próxima verificación de eventos vencidos: {ProximaEjecucion}",
                        proximaEjecucion);

                    await Task.Delay(
                        tiempoEspera,
                        stoppingToken);

                    if (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }

                    using var scope = _serviceScopeFactory.CreateScope();

                    var vencimientoEventoService =
                        scope.ServiceProvider
                            .GetRequiredService<IVencimientoEventoService>();

                    var resultado =
                        await vencimientoEventoService
                            .VerificarEventosVencidosAsync();

                    if (!resultado.Exito)
                    {
                        _logger.LogError(
                            "La verificación automática de eventos vencidos finalizó con error: {Mensaje}",
                            resultado.Mensaje);
                    }
                    else
                    {
                        _logger.LogInformation(
                            "La verificación automática de eventos vencidos finalizó correctamente.");
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Se produjo un error inesperado en el servicio automático de vencimiento de eventos.");
                }
            }

            _logger.LogInformation(
                "Servicio automático de vencimiento de eventos detenido.");
        }
    }
}