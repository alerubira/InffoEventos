using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    public class Usuario
    {
        [Key]
        public int idUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string apellido { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string claveHash  { get; set; } = string.Empty;

        [StringLength(30)]
        public string? telefono { get; set; }

        [StringLength(150)]
        public string? nombre_organizacion { get; set; }

        [StringLength(255)]
        public string? logo { get; set; }

        [StringLength(255)]
        public string? banner { get; set; }

        [Required]
        public DateTime fecha_registro { get; set; }

        [ForeignKey("Rol")]
        public int idRol { get; set; }

        public Rol? Rol { get; set; }
    }
}