using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{       
public class EventoCrearVM
{
    [Required]
    [Display(Name = "Título")]
    [StringLength(150)]
    public string titulo { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Tipo de evento")]
    public int idTipoEvento { get; set; }

    [Required]
    [Display(Name = "Fecha del evento")]
    public DateTime fechaEvento { get; set; }

    #region Ubicación

    [Required]
    [Display(Name = "Nombre del lugar")]
    [StringLength(150)]
    public string nombreLugar { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Dirección")]
    [StringLength(255)]
    public string direccion { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Ciudad")]
    [StringLength(100)]
    public string ciudad { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Provincia")]
    [StringLength(100)]
    public string provincia { get; set; } = string.Empty;

    [Required]
    [Display(Name = "País")]
    [StringLength(100)]
    public string pais { get; set; } = string.Empty;

    #endregion
}
}