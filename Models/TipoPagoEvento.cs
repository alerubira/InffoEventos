using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    [Table("tipopagoevento")]
    public class TipoPagoEvento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CantidadMeses { get; set; }

        [Required]
        [Column("precio", TypeName = "decimal(10,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo.")]
        public decimal Precio { get; set; }

       
        public bool Activo { get; set; } = true;

        
    }
}