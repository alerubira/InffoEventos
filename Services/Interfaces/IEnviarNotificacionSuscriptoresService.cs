using InffoEventos.Models;

namespace InffoEventos.Services.Interfaces
{
    public interface IEnviarNotificacionSuscriptoresService
    {
        Task<ResultadoOperacion> EnviarAsync(Evento evento, Notificacion notificacion);
    }
}
