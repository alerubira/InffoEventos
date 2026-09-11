using InffoEventos.Models;
using InffoEventos.Enums;

namespace InffoEventos.Services.Interfaces
{
    public interface IEnviarNotificacionSuscriptoresService
    {
        Task<ResultadoOperacion> EnviarAsync(Evento evento, Notificacion notificacion,SituacionNotificacion situacion);
    }
}
