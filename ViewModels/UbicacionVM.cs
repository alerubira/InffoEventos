using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{       
public class UbicacionVM
{
     [Required]
    [Display(Name = "Codigo Interno")]
    public int idEvento { get; set; }
    [Required]
    [Display(Name = "ID de la ubicación")]
    public int idUbicacion { get; set; }

    [Required(ErrorMessage = "El nombre del lugar es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre del lugar no puede superar los 150 caracteres.")]
    [Display(Name = "Nombre del lugar")]
    public string nombreLugar { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(255, ErrorMessage = "La dirección no puede superar los 255 caracteres.")]
    [Display(Name = "Dirección")]
    public string direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [StringLength(100, ErrorMessage = "La ciudad no puede superar los 100 caracteres.")]
    [Display(Name = "Ciudad")]
    public string ciudad { get; set; } = string.Empty;

    [Required(ErrorMessage = "La provincia es obligatoria.")]
    [StringLength(100, ErrorMessage = "La provincia no puede superar los 100 caracteres.")]
    [Display(Name = "Provincia")]
    public string provincia { get; set; } = string.Empty;

    [Required(ErrorMessage = "El país es obligatorio.")]
    [StringLength(100, ErrorMessage = "El país no puede superar los 100 caracteres.")]
    [Display(Name = "País")]
    public string pais { get; set; } = string.Empty;


    /*[Required (ErrorMessage =  "La descripción es obligatoria.")]
    [Display(Name = "Descripcion")]
    [StringLength(5000)]
     public string descripcion { get; set; } = string.Empty;*/
}
}