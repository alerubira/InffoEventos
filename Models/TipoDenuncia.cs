using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace InffoEventos.Models
{
    [Table("tipo_denuncia")]
    public class TipoDenuncia
    {
        [Key]
        [Column("id_tipo_denuncia")]
        [Display(Name = "ID del Tipo de Denuncia")]
        public int idTipoDenuncia { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de denuncia es obligatorio.")]
        [Display(Name = "Nombre del Tipo de Denuncia")]
        [StringLength(50, ErrorMessage = "El nombre del tipo de denuncia no puede exceder los 50 caracteres.")]
        public string nombre { get; set; } = string.Empty;
    }
}