using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.DTOs;
using InffoEventos.Enums;
using InffoEventos.Helpers;
using InffoEventos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Services
{
        public class AuspicianteService : IAuspicianteService
        {
            private readonly IUsuarioActualService _usuarioActual;
            private readonly IAuspicianteRepository _auspicianteRepository;
            private readonly IEventoRepository _eventoRepository;
            private readonly IPagoAuspicianteRepository _pagoAuspicianteRepository;
              private readonly AppDbContext _context;
              private readonly ILogger<AuspicianteService> _logger;
        
        public AuspicianteService(IAuspicianteRepository auspicianteRepository,
         IUsuarioActualService usuarioActual,
         IEventoRepository eventoRepository,
         IPagoAuspicianteRepository pagoAuspicianteRepository,
         AppDbContext context,ILogger<AuspicianteService> logger)
        {
            _auspicianteRepository = auspicianteRepository;
            _usuarioActual = usuarioActual;
            _eventoRepository = eventoRepository;
            _pagoAuspicianteRepository= pagoAuspicianteRepository;
            _context = context;
             _logger = logger;
        }
        public async Task<ResultadoOperacion<Auspiciante?>> ObtenerAuspiciantePorId(int idAuspiciante)
        {
            var resultado= await _auspicianteRepository.ObtenerAuspicianteCompleto(idAuspiciante);
            if (resultado == null)
            {
                return ResultadoOperacion<Auspiciante?>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            return ResultadoOperacion<Auspiciante?>.Ok(resultado);
        }
        public async Task<ResultadoOperacion<List<Auspiciante>>> ObtenerAuspiciantesPorEvento(int idEvento)
        {

            var valid = await ValidarAcceso(idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<List<Auspiciante>>.Fail(valid.Mensaje!);
            }
            var auspiciantes = await _auspicianteRepository.ObtenerPorEvento(idEvento);
            return ResultadoOperacion<List<Auspiciante>>.Ok(auspiciantes);
        }
        public async Task<ResultadoOperacion<int>> ObtenerCantidadAuspiciantesPorEvento(int idEvento)
        {
            var valid = await ValidarAcceso(idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<int>.Fail(valid.Mensaje!);
            }
            var cantidadAuspiciantes= await _auspicianteRepository.ContarAuspiciantesPorEvento(idEvento);
            return ResultadoOperacion<int>.Ok(cantidadAuspiciantes);
        }
        public async Task<ResultadoOperacion> CrearAuspiciante(Auspiciante model, IFormFile? bannerAuspiciante)
        {
             var valid = await ValidarAcceso(model.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion<int>.Fail(valid.Mensaje!);
            }
            int capacidad = await _pagoAuspicianteRepository
               .ObtenerCapacidadAuspiciantesAsync(model.idEvento);

            int cantidadActual = await _auspicianteRepository
                .ContarAuspiciantesPorEvento(model.idEvento);

            if (cantidadActual >= capacidad)
            {
                return ResultadoOperacion.Fail("Debe comprar otro pack");
            }
            if(bannerAuspiciante != null)
            {
                 var validacion = ImagenHelper.ValidarImagen(bannerAuspiciante);

                if (!validacion.Exito)
                {
                    return ResultadoOperacion.Fail(
                        validacion.Mensaje ?? "Archivo no válido. Asegúrese de que el archivo sea una imagen y no exceda el tamaño permitido.");
                }
            }
            
            //string? imagenGuardada = null;

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _auspicianteRepository.CrearAsync(model);
                if(bannerAuspiciante != null)
                {
                    string nombreArchivo = $"bannerAuspiciante-{model.idAuspiciante}";

                    var resultadoImagen = await ImagenHelper.ActualizarImagenAsync(
                                                            model.imagen,
                                                            bannerAuspiciante,
                                                            Rutas.BANNERS_AUSPICIANTE,
                                                            nombreArchivo,
                                                            TipoImagen.BannerAuspiciante);
                    if (!resultadoImagen.Exito)
                        {
                            throw new Exception(resultadoImagen.Mensaje ?? MensajesSistema.ErrorAlGuardar);
                        }

                    model.imagen=resultadoImagen.Datos;
                }
                 

            await _auspicianteRepository.GuardarCambiosAsync();

                 await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();

                if (!string.IsNullOrEmpty(model.imagen))
                {
                    ImagenHelper.EliminarImagen(
                        model.imagen);
                }

                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }

            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion> EditarAuspiciante(
            Auspiciante model,
            IFormFile? bannerAuspiciante)
        {
            var valid = await ValidarAcceso(model.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion.Fail(valid.Mensaje!);
            }

            var auspiciante = await _auspicianteRepository
                .ObtenerAuspicianteCompleto(model.idAuspiciante);

            if (auspiciante == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Actualizar datos
                auspiciante.nombre = model.nombre;
                auspiciante.datosComplementarios = model.datosComplementarios;

                // Imagen
                if (bannerAuspiciante != null)
                {
                    var validacion = ImagenHelper.ValidarImagen(bannerAuspiciante);

                    if (!validacion.Exito)
                    {
                        return ResultadoOperacion.Fail(validacion.Mensaje!);
                    }

                    string nombreArchivo = $"bannerAuspiciante-{auspiciante.idAuspiciante}";

                    var resultadoImagen = await ImagenHelper.ActualizarImagenAsync(
                        auspiciante.imagen,
                        bannerAuspiciante,
                        Rutas.BANNERS_AUSPICIANTE,
                        nombreArchivo,
                        TipoImagen.BannerAuspiciante);

                    if (!resultadoImagen.Exito)
                    {
                        throw new Exception(resultadoImagen.Mensaje);
                    }

                    auspiciante.imagen = resultadoImagen.Datos;
                }

                await _auspicianteRepository.GuardarCambiosAsync();

                await transaction.CommitAsync();

                return ResultadoOperacion.Ok(MensajesSistema.EXITO);
            }
            catch
            {
                await transaction.RollbackAsync();

                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlGuardar);
            }
        }
        public async Task<ResultadoOperacion> EliminarAuspiciante(int idAuspiciante)
        {
            var auspiciante= await _auspicianteRepository.ObtenerAuspicianteCompleto(idAuspiciante);
            if(auspiciante == null)
                 return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            var valid = await ValidarAcceso(auspiciante.idEvento);
            if (!valid.Exito)
            {
                return ResultadoOperacion.Fail(valid.Mensaje!);
            }
            var borrar = await _auspicianteRepository.EliminarAuspiciante(auspiciante.idAuspiciante);

            if (!borrar)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ErrorAlEliminar);
            }

            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(auspiciante.imagen))
            {
                var resultado=ImagenHelper.EliminarImagen(auspiciante.imagen);
                 if (!resultado.Exito)
                    {
                        _logger.LogWarning(
                            "No se pudo eliminar la imagen '{Imagen}' del auspiciante {IdAuspiciante}. Motivo: {Mensaje}",
                            auspiciante.imagen,
                            auspiciante.idAuspiciante,
                            resultado.Mensaje);
                    }
            }

            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        private async Task<ResultadoOperacion<Evento>> ValidarAcceso(int idEvento)
        {
             Evento? evento = await _eventoRepository.ObtenerEventoCompleto(idEvento);
            if (evento == null || evento.estadoEvento == EstadoEvento.Cancelado|| evento.estadoEvento == EstadoEvento.Vencido)
            {
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            if (evento.idUsuario != _usuarioActual.IdUsuario)
            {
                return ResultadoOperacion<Evento>.Fail(MensajesSistema.NoAutorizado);
            }
            return ResultadoOperacion<Evento>.Ok(evento);

        }
    }
}