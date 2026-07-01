using Microsoft.EntityFrameworkCore;
using InffoEventos.Data;
using InffoEventos.Enums;
using InffoEventos.Helpers;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using InffoEventos.Services.Interfaces;
using InffoEventos.Constants;
using InffoEventos.ViewModels;

namespace InffoEventos.Services
{
    public class EventoService : IEventoService
    {
        private readonly AppDbContext _context;
        private readonly IEventoRepository _eventoRepository;
        private readonly IUbicacionRepository _ubicacionRepository;
        private readonly IUsuarioActualService _usuarioActual;


        public EventoService(
            AppDbContext context,
            IEventoRepository eventoRepository,
            IUbicacionRepository ubicacionRepository,
            IUsuarioActualService usuarioActual)
        {
            _context = context;
            _eventoRepository = eventoRepository;
            _ubicacionRepository = ubicacionRepository;
            _usuarioActual = usuarioActual;
        }

        public async Task<ResultadoOperacion<int>> CrearBorradorAsync(
         EventoCrearVM vm)
        {
            var idUsuario = _usuarioActual.IdUsuario;
            if (idUsuario == null)
            {
                return ResultadoOperacion<int>.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }
            if (vm.fechaEvento.Date < DateTime.Today)
                {
                    return ResultadoOperacion<int>.Fail(
                        "La fecha del evento no puede ser anterior a la fecha actual.");
                }
            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var ubicacion =
                    await _ubicacionRepository.BuscarAsync(
                        vm.nombreLugar,
                        vm.direccion,
                        vm.ciudad,
                        vm.provincia,
                        vm.pais);

                if (ubicacion == null)
                {
                    ubicacion = new Ubicacion
                    {
                        nombreLugar = vm.nombreLugar,
                        direccion = vm.direccion,
                        ciudad = vm.ciudad,
                        provincia = vm.provincia,
                        pais = vm.pais
                    };

                    await _ubicacionRepository.CrearAsync(ubicacion);

                    await _context.SaveChangesAsync();
                }

                var slug = await GenerarSlugUnicoAsync(vm.titulo);

                var evento = new Evento
                {
                    titulo = vm.titulo,
                    slug = slug,
                    idTipoEvento = vm.idTipoEvento,
                    idUsuario = (int)idUsuario,
                    idUbicacion = ubicacion.idUbicacion,
                    fechaEvento = vm.fechaEvento,
                    estadoEvento = EstadoEvento.Borrador
                };

                await _eventoRepository.CrearAsync(evento);

                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();

                return ResultadoOperacion<int>.Ok(
                    evento.idEvento,
                    MensajesSistema.EXITO);
            }
            catch (Exception ex)
            {
                await transaccion.RollbackAsync();

                return ResultadoOperacion<int>.Fail(
                    MensajesSistema.ErrorAlGuardar + ": " + ex.Message);
            }
        }
        private async Task<string> GenerarSlugUnicoAsync(string titulo)
        {
            var slugBase = SlugHelper.GenerarSlug(titulo);

            var slug = slugBase;
            var contador = 1;

            while (await _eventoRepository.ExisteSlugAsync(slug))
            {
                slug = $"{slugBase}-{contador}";
                contador++;
            }

            return slug;
        }
        public async Task<ResultadoOperacion<List<Evento>>> ObtenerEventosPorOrganizador()
        {
                var idUsuario = _usuarioActual.IdUsuario;
                if (idUsuario == null)
                {
                    return ResultadoOperacion<List<Evento>>.Fail(
                        MensajesSistema.NoAutorizado);
                }
                var eventos = await _eventoRepository.ObtenerPorOrganizador((int)idUsuario);
                return ResultadoOperacion<List<Evento>>.Ok(eventos);
          
        }
        public async Task<ResultadoOperacion<Evento>> ObtenerEventoCompleto(int idEvento)
        {
            var evento = await _eventoRepository.ObtenerEventoCompleto(idEvento);
            if (evento == null)
            {
                return ResultadoOperacion<Evento>.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<Evento>.Ok(evento);
        }
    }
}