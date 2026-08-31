using System.ComponentModel.DataAnnotations;
using InffoEventos.Enums;
namespace InffoEventos.ViewModels
{       
    public class EventoModificarEstadoVM
    {
        [Required]
        [Display(Name = "Codigo Interno")]
        public int idEvento { get; set; }
         [Required]
        [Display(Name = "Estado del Evento")]
        public EstadoEvento estadoEvento { get; set; }

        public MotivoVencimientoEvento? motivoVencimiento{ get; set; }
    }
}