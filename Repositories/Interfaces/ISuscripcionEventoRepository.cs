using InffoEventos.ViewModels;
namespace InffoEventos.Repositories.Interfaces
{
    public interface ISuscripcionEventoRepository
    {
        Task VincularSuscriptorAsync(SuscripcionEventoVM suscripcion);
        Task<List<string>> ObtenerEmailsPorEventoAsync(int idEvento);
    }
}
