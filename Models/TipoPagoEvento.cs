using System.ComponentModel.DataAnnotations;

namespace InffoEventos.Models
{
    public class TipoPagoEvento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CantidadMeses { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo.")]
        public decimal Precio { get; set; }

       
        public bool Activo { get; set; } = true;

        
    }
}