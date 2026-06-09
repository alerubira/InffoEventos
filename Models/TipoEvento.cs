using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace InffoEventos.Models
{
    [Table("tipo_evento")]
    public class TipoEvento
    {
        [Key]
        [Column("id_tipo_evento")]
        [Display(Name = "ID del Tipo de Evento")]
        public int idTipoEvento { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de evento es obligatorio.")]
        [Display(Name = "Nombre del Tipo de Evento")]
        [StringLength(50, ErrorMessage = "El nombre del tipo de evento no puede exceder los 50 caracteres.")]
        public string nombre { get; set; } = string.Empty;
    }
}