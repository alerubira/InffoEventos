using InffoEventos.Models;

namespace InffoEventos.Services.Interfaces
{
    public interface IWebPushService
    {
        Task<ResultadoOperacion> EnviarAsync(
            Evento evento,
            Notificacion notificacion,
            string titulo);
    }
}