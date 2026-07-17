using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{       
public class ReglasIngresoVM
{
     [Required]
    [Display(Name = "Codigo Interno")]
    public int idEvento { get; set; }

    [Required (ErrorMessage =  "Las reglas de ingreso son obligatorias.")]
    [Display(Name = "Reglas de ingreso")]
    [StringLength(1000)]
     public string reglasIngreso { get; set; } = string.Empty;
}
}