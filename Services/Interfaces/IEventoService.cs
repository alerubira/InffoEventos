using InffoEventos.ViewModels;
using InffoEventos.Models;

namespace InffoEventos.Services.Interfaces
{
    public interface IEventoService
    {
        Task<ResultadoOperacion<int>> CrearBorradorAsync(
            EventoCrearVM vm);
        Task<ResultadoOperacion<List<Evento>>> ObtenerEventosPorOrganizador();
        Task<ResultadoOperacion<Evento>> ObtenerEventoCompleto(int idEvento);
    }
}