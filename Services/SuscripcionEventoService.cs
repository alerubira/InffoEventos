using InffoEventos.Constants;
using InffoEventos.Enums;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using InffoEventos.Services.Interfaces;
using InffoEventos.ViewModels;

namespace InffoEventos.Services
{
    public class SuscripcionEventoService : ISuscripcionEventoService
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly ISuscripcionEventoRepository _suscripcionRepository;
        private readonly IEmailVerificationService _emailVerificationService;

        public SuscripcionEventoService(
            IEventoRepository eventoRepository,
            ISuscripcionEventoRepository suscripcionRepository,
            IEmailVerificationService emailVerificationService)
        {
            _eventoRepository = eventoRepository;
            _suscripcionRepository = suscripcionRepository;
            _emailVerificationService = emailVerificationService;
        }

        public async Task<ResultadoOperacion<string>> ObtenerNombreEventoPublico(int idEvento)
        {
            var evento = await ObtenerEventoPublico(idEvento);
            if (!evento.Exito || evento.Datos == null)
                return ResultadoOperacion<string>.Fail(evento.Mensaje!);

            return ResultadoOperacion<string>.Ok(evento.Datos.titulo);
        }

        public async Task<ResultadoOperacion> SolicitarVerificacion(SuscripcionEventoVM suscripcion)
        {
            var evento = await ObtenerEventoPublico(suscripcion.IdEvento);
            if (!evento.Exito)
                return ResultadoOperacion.Fail(evento.Mensaje!);

            var email = suscripcion.Email.Trim().ToLowerInvariant();
            return await _emailVerificationService.GenerarCodigo(email);
        }

        public async Task<ResultadoOperacion> ConfirmarSuscripcion(
            SuscripcionEventoVM suscripcion,
            string codigo)
        {
            var evento = await ObtenerEventoPublico(suscripcion.IdEvento);
            if (!evento.Exito)
                return ResultadoOperacion.Fail(evento.Mensaje!);

            var email = suscripcion.Email.Trim().ToLowerInvariant();
            var verificacion = await _emailVerificationService.ValidarCodigo(email, codigo);
            if (!verificacion.Exito)
                return verificacion;

            try
            {
                await _suscripcionRepository.VincularSuscriptorAsync(email, suscripcion.IdEvento);
                return ResultadoOperacion.Ok("Te inscribiste al evento correctamente.");
            }
            catch
            {
                return ResultadoOperacion.Fail(
                    "No se pudo completar la inscripción. Intentá nuevamente.");
            }
        }

        private async Task<ResultadoOperacion<Evento>> ObtenerEventoPublico(int idEvento)
        {
            var evento = await _eventoRepository.ObtenerEventoCompleto(idEvento);
            var ahora = DateTime.Now;

            if (evento == null ||
                evento.estadoEvento != EstadoEvento.Publicado ||
                !evento.fechaInicioPublicacion.HasValue ||
                !evento.fechaFinPublicacion.HasValue ||
                evento.fechaInicioPublicacion > ahora ||
                evento.fechaFinPublicacion < ahora)
            {
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            return ResultadoOperacion<Evento>.Ok(evento);
        }
    }
}
