using InffoEventos.Constants;
using InffoEventos.ViewModels;
using InffoEventos.Models;

namespace InffoEventos.Services.Interfaces
{
    public interface ISuscripcionEventoService
    {
        Task<ResultadoOperacion<string>> ObtenerNombreEventoPublico(int idEvento);
        Task<ResultadoOperacion> SolicitarVerificacion(SuscripcionEventoVM suscripcion);
        Task<ResultadoOperacion> ConfirmarSuscripcion(SuscripcionEventoVM suscripcion, string codigo);
    }
}
