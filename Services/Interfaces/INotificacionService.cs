using InffoEventos.Models;
using InffoEventos.ViewModels;
public interface INotificacionService
{
    
   
    Task<ResultadoOperacion<Notificacion>> CrearNotificacion(Notificacion model);
   Task<ResultadoOperacion<NotificacionesEventoVM>> ObtenerNotificacionesPorEvento(int idEvento);
    
    Task<ResultadoOperacion<Notificacion>> ModificarNotificacion(Notificacion model);
    Task<ResultadoOperacion> EliminarNotificacion(int idNotificacion);
    Task<ResultadoOperacion<Notificacion>> ObtenerNotificacionPorId(int idNotificacion);

}