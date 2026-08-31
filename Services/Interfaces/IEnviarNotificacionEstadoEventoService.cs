using InffoEventos.Models;
using InffoEventos.Enums;
namespace InffoEventos.Services.Interfaces
{
    public interface IEnviarNotificacionEstadoEventoService
    {
    
        Task<ResultadoOperacion> EnviarNotificacionOrganizadorAsync(
            string titulo,EstadoEvento estado,string email,MotivoVencimientoEvento? motivoVencimiento);
        
       }
}