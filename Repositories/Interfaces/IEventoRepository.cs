using InffoEventos.Models;
using InffoEventos.Enums;


    public interface IEventoRepository
    {
        Task CrearAsync(Evento evento);
        Task<bool> ExisteSlugAsync(string slug);
        Task<List<Evento>> ObtenerPorOrganizador(int idOrganizador);
        Task<Evento?> ObtenerEventoCompleto(int idEvento);
        Task<bool> ActualizarEventoAsync(Evento evento);
        Task<int> ContarEventosPorUbicacionAsync(int idUbicacion);
        Task<List<Evento>> ObtenerEventosPublicadosAsync();
        Task<List<Evento>> ObtenerEventosPublicadosPorTipoAsync(int idTipoEvento);
        Task<List<Evento>> ObtenerEventosPublicadosPorProvinciaAsync(
         string provincia);
        Task<List<Evento>> ObtenerEventosPublicadosPorLocalidadAsync(
         string localidad); 

        Task<Evento?> ObtenerPorSlugAsync(string slug);
        Task<List<Evento>> ObtenerEventosAsync ();
        Task<List<Evento>> ObtenerEventosPorEstadoAsync (EstadoEvento estado);
        Task<List<Evento>> ObtenerEventosPublicadosVencidosPorFechaEventoAsync();

        Task<List<Evento>> ObtenerEventosPublicadosVencidosPorFinPublicacionAsync();
        Task<List<Evento>> ObtenerEventosVencidosEliminablesAsync();
        Task<Evento?> ObtenerEventoVencidoEliminableAsync(int idEvento);
    }
