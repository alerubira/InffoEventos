using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace InffoEventos.Models
{
    [Table("Rol")]
    public class Rol
    {
        [Key]
        [Column("id_rol")]
        [Display(Name = "ID del Rol")]
        public int idRol { get; set; }

        [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
        [Display(Name = "Nombre del Rol")]
        [StringLength(50, ErrorMessage = "El nombre del rol no puede exceder los 50 caracteres.")]
        public string nombre { get; set; } = string.Empty;
    }
}