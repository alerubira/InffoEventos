namespace InffoEventos.Repositories.Interfaces
{
    public interface ISuscripcionEventoRepository
    {
        Task VincularSuscriptorAsync(string email, int idEvento);
    }
}
