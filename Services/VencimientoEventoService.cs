using InffoEventos.Enums;
using InffoEventos.Models;
using InffoEventos.Services.Interfaces;
using InffoEventos.ViewModels;
using InffoEventos.Constants;

namespace InffoEventos.Services
{
    public class VencimientoEventoService : IVencimientoEventoService
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly IEventoService _eventoService;
        private readonly ILogger<VencimientoEventoService> _logger;

        public VencimientoEventoService(
            IEventoRepository eventoRepository,
            IEventoService eventoService,
            ILogger<VencimientoEventoService> logger)
        {
            _eventoRepository = eventoRepository;
            _eventoService = eventoService;
            _logger = logger;
        }

        public async Task<ResultadoOperacion> VerificarEventosVencidosAsync()
        {
            try
            {
                var eventosVencidosPorFecha =
                    await _eventoRepository.ObtenerEventosPublicadosVencidosPorFechaEventoAsync();

                foreach (var evento in eventosVencidosPorFecha)
                {
                    try
                    {
                        var vm = new EventoModificarEstadoVM
                        {
                            idEvento = evento.idEvento,
                            estadoEvento = EstadoEvento.Vencido,
                            motivoVencimiento = MotivoVencimientoEvento.FechaEvento
                        };

                        var resultado =
                            await _eventoService.ActualizarEstadoEvento(vm);

                        if (!resultado.Exito)
                        {
                            _logger.LogError(
                                "No se pudo procesar el vencimiento del evento {IdEvento} por fecha del evento. Mensaje: {Mensaje}",
                                evento.idEvento,
                                resultado.Mensaje);

                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Error inesperado al procesar el vencimiento del evento {IdEvento} por fecha del evento.",
                            evento.idEvento);

                        continue;
                    }
                }

                var eventosVencidosPorPublicacion =
                    await _eventoRepository.ObtenerEventosPublicadosVencidosPorFinPublicacionAsync();

                foreach (var evento in eventosVencidosPorPublicacion)
                {
                    try
                    {
                        var vm = new EventoModificarEstadoVM
                        {
                            idEvento = evento.idEvento,
                            estadoEvento = EstadoEvento.Vencido,
                            motivoVencimiento = MotivoVencimientoEvento.FinPublicacion
                        };

                        var resultado =
                            await _eventoService.ActualizarEstadoEvento(vm);

                        if (!resultado.Exito)
                        {
                            _logger.LogError(
                                "No se pudo procesar el vencimiento del evento {IdEvento} por finalización de publicación. Mensaje: {Mensaje}",
                                evento.idEvento,
                                resultado.Mensaje);

                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Error inesperado al procesar el vencimiento del evento {IdEvento} por finalización de publicación.",
                            evento.idEvento);

                        continue;
                    }
                }

                return ResultadoOperacion.Ok(MensajesSistema.EXITO);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error general al verificar los eventos vencidos.");

                return ResultadoOperacion.Fail(
                    "No fue posible verificar los eventos vencidos.");
            }
        }
    }
}