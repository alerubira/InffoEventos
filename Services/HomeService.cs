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
    public class HomeService : IHomeService
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly ITipoEventoRepository _tipoEventoRepository;
        private readonly IGeorefService _georefService;


        public HomeService(
            IEventoRepository eventoRepository,
            ITipoEventoRepository tipoEventoRepository,
            IGeorefService georefService)
        {
             _eventoRepository = eventoRepository;
             _tipoEventoRepository = tipoEventoRepository;
             _georefService = georefService;
        }
        public async Task<ResultadoOperacion<HomeIndexVM>> ObtenerEventosPublicadosAsync(
            int? idTipoEvento,
            string? provincia,
            string? localidad
        )
        {
            var provincias = await _georefService.ObtenerProvinciasAsync();
            List<Evento> eventos;
            if (!string.IsNullOrWhiteSpace(localidad))
            {
                eventos = await _eventoRepository
                    .ObtenerEventosPublicadosPorLocalidadAsync(localidad);
            }
            else if (!string.IsNullOrWhiteSpace(provincia))
            {
                eventos = await _eventoRepository
                    .ObtenerEventosPublicadosPorProvinciaAsync(provincia);
            }
            else if (idTipoEvento == null)
            {
                eventos = await _eventoRepository
                    .ObtenerEventosPublicadosAsync();
            }
            else
            {
                eventos = await _eventoRepository
                    .ObtenerEventosPublicadosPorTipoAsync(idTipoEvento.Value);
            }
            var tiposEventos = await _tipoEventoRepository.ObtenerTiposEventoConCantidadAsync();
             
             string mensajeEventos;

            if (!eventos.Any())
            {
                if(!string.IsNullOrWhiteSpace(localidad))
                {
                    mensajeEventos =
                        $"Todavía no hay eventos publicados en {localidad}.";
                }
                else if (!string.IsNullOrWhiteSpace(provincia))
                {
                    mensajeEventos =
                        $"Todavía no hay eventos publicados en {provincia}.";
                }
                else if (idTipoEvento.HasValue)
                {
                    mensajeEventos =
                        "Todavía no hay eventos publicados de esta categoría.";
                }
                else
                {
                    mensajeEventos =
                        "Todavía no hay eventos publicados. Pronto encontrarás aquí los próximos eventos.";
                }
            }
            else
            {
                mensajeEventos = string.Empty;
            }

            var vm = new HomeIndexVM
            {
                        Eventos= eventos.Select(e => new EventoCardVM
                        {
                            IdEvento = e.idEvento,
                            Titulo = e.titulo,
                            Slug = e.slug,
                            ImagenPrincipal = e.imagenPrincipal,
                            FechaEvento = e.fechaEvento,
                            PrecioEntrada = e.precioEntrada,
                            TipoEvento = e.TipoEvento?.nombre ?? string.Empty,
                            Ubicacion = e.Ubicacion?.nombreLugar ?? string.Empty
                        }).ToList(),
                         TiposEvento = tiposEventos ?? new List<TipoEventoFiltroVM>(),
                         Provincias = provincias ?? new List<ProvinciaDTO>(),
                         MensajeEventos = mensajeEventos
            } ; 
            return ResultadoOperacion<HomeIndexVM>.Ok(vm);;
        }
    }

}