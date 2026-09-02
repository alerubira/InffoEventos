using InffoEventos.Models;
public interface INotificacionRepository
{
    
    Task<Notificacion?> CrearNotificacion(Notificacion model);
    Task<Notificacion?> EditarNotificacion(Notificacion model);
    Task<Notificacion?> ObtenerNotificacionPorId(int idNotificacion);
     Task<Boolean> EliminarNotificacion(int idNotificacion);
    Task<List<Notificacion>> ObtenerNotificacionesPorEvento (int idEvento);


}