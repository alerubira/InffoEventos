using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{       
public class DescripcionEventoVM
{
     [Required]
    [Display(Name = "Codigo Interno")]
    public int idEvento { get; set; }

    [Required (ErrorMessage =  "La descripción es obligatoria.")]
    [Display(Name = "Descripcion")]
    [StringLength(5000)]
     public string descripcion { get; set; } = string.Empty;
}
}