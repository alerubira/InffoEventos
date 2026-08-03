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


        public HomeService(
            IEventoRepository eventoRepository)
        {
             _eventoRepository = eventoRepository;
        }
        public async Task<ResultadoOperacion<HomeIndexVM>> ObtenerEventosPublicadosAsync()
        {
            var eventos = await _eventoRepository.ObtenerEventosPublicadosAsync();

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
                        }).ToList()
            } ; 
            return ResultadoOperacion<HomeIndexVM>.Ok(vm);;
        }
    }

}