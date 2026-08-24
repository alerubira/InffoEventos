using InffoEventos.Models;
namespace InffoEventos.Services.Interfaces
{
    public interface IEnviarNotificacionDenunciaService
    {
    
        Task<ResultadoOperacion> EnviarNotificacionDenuncianteAsync(
            int idDenuncia);
        
        Task<ResultadoOperacion>  EnviarNotificacionDenunciadoAsync(
            int idDenuncia);
    
    }
}