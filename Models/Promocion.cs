using System.ComponentModel.DataAnnotations;

namespace InffoEventos.Models
{
    public class Promocion
    {
        [Key]
        public int IdPromocion { get; set; }

        [Required]
        [StringLength(50)]
        public string Codigo { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Descripcion { get; set; }

        [Required]
        [Range(0, 100)]
        public int PorcentajeDescuento { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        public int? CantidadMaximaUsos { get; set; }

        public int CantidadUsos { get; set; } = 0;

        public bool Activa { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}