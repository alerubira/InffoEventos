using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{       
public class InformacionEntradasVM
{
     [Required]
    [Display(Name = "Codigo Interno")]
    public int idEvento { get; set; }

    [Required (ErrorMessage =  "El lugar de venta es obligatorio.")]
    [Display(Name = "lugar de venta")]
    [StringLength(1000)]
     public string lugarVenta { get; set; } = string.Empty;
     [Required (ErrorMessage =  "El precio de la entrada es obligatorio.")]
    [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo.")]
     public decimal? precioEntrada { get; set; }
}
}