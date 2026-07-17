using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{       
public class AccesibilidadVM
{
     [Required]
    [Display(Name = "Codigo Interno")]
    public int idEvento { get; set; }

    [Required (ErrorMessage =  "La información de accesibilidad es obligatoria.")]
    [Display(Name = "Accesibilidad")]
    [StringLength(1000)]
     public string accesibilidad { get; set; } = string.Empty;
}
}