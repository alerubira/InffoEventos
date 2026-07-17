using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{       
public class ContactoEventoVM
{
     [Required]
    [Display(Name = "Codigo Interno")]
    public int idEvento { get; set; }
     [Display(Name = "Información de Contacto")]
    [StringLength(255)]
    public string? informacionContacto { get; set; }
    [Display(Name = "Redes Sociales")]
    [StringLength(255)]
    public string? redesSociales { get; set; }
    [Display(Name = "Sitio Web")]
    [StringLength(255)]
    public string? sitioWeb { get; set; }
}
}