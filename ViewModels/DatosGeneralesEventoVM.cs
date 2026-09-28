using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{       
public class DatosGeneralesEventoVM
{
    [Required]
    [Display(Name = "Codigo Interno")]
    public int idEvento { get; set; }

    [Required (ErrorMessage =  "El título es obligatorio.")]
    [Display(Name = "Título")]
    [StringLength(150)]
    public string titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El Tipo de Evento es obligatoria.")]
    [Display(Name = "Tipo de evento")]
    public int idTipoEvento { get; set; }

    [Required(ErrorMessage = "La fecha del evento es obligatoria.")]
    [Display(Name = "Fecha del evento")]
    public DateTime fechaEvento { get; set; }

     [Required (ErrorMessage =  "La hora del evento es obligatoria.")]
    [Display(Name = "Hora del evento")]
    public TimeSpan? horaEvento { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo.")]
     public decimal? precioEntrada { get; set; }
}
}