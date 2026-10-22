using InffoEventos.ViewModels;
using InffoEventos.Models;
namespace InffoEventos.Repositories.Interfaces
{
    public interface ISuscripcionEventoRepository
    {
        Task VincularSuscriptorAsync(SuscripcionEventoVM suscripcion);
        Task<List<string>> ObtenerEmailsPorEventoAsync(int idEvento);
        Task<List<SuscripcionPush>> ObtenerSuscripcionesPushPorEventoAsync(int idEvento);
        Task EliminarSuscripcionPushAsync(int idSuscripcionPush);
    }
}
