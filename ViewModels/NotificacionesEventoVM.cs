using System.ComponentModel.DataAnnotations;
using InffoEventos.Models;
namespace InffoEventos.ViewModels
{
    public class NotificacionesEventoVM
{
    public int idEvento { get; set; }

    public string nombreEvento { get; set; } = string.Empty;

    public List<Notificacion> Notificaciones { get; set; }
        = new List<Notificacion>();
}
}