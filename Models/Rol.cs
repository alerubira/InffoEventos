using System.ComponentModel.DataAnnotations;

namespace InffoEventos.Models
{
    public class Rol
    {
        [Key]
        public int idRol { get; set; }

        [Required]
        [StringLength(50)]
        public string nombre { get; set; } = string.Empty;
    }
}