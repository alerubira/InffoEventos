using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    [Table("Rol")]
    public class Rol
    {
        [Key]
        [Column("id_rol")]
        public int idRol { get; set; }

        [Required]
    
        [StringLength(50)]
        public string nombre { get; set; } = string.Empty;
    }
}