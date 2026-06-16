using InffoEventos.Models;

namespace InffoEventos.Repositories.Interfaces
{
    public interface IEventoRepository
    {
        Task CrearAsync(Evento evento);
        Task<bool> ExisteSlugAsync(string slug);
        Task<List<Evento>> ObtenerPorOrganizador(int idOrganizador);
        Task<Evento?> ObtenerEventoompleto(int idEvento);
    }
}