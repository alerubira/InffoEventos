using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    public class TipoPagoAuspiciante
    {
        [Key]
        [DisplayName("ID del Tipo de Pago")]
        public int Id { get; set; }

        [Required]
        [Column("cantidad_auspiciantes")]
        [DisplayName("Cantidad de Auspiciantes")]
        public int CantidadAuspiciantes { get; set; }

        [Required]
        [Column("precio", TypeName = "decimal(10,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo.")]
        [DisplayName("Precio")]
        public decimal Precio { get; set; }

        [DisplayName("Activo")]
        public bool Activo { get; set; } = true;

        
    }
}