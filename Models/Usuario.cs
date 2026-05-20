using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_usuario")]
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
        [Column("clave_hash")]
        public string claveHash  { get; set; } = string.Empty;

        [StringLength(30)]
        public string? telefono { get; set; }

        [StringLength(150)]
        [Column("nombre_organizacion")]
        public string? nombreOrganizacion { get; set; }

        [StringLength(255)]
        public string? logo { get; set; }

        [StringLength(255)]
        public string? banner { get; set; }

        [Required]
        [Column("fecha_registro")]
        public DateTime fechaRegistro { get; set; }

        [Required]
        [Column("id_rol")]
        public int idRol { get; set; }

        [Required]
        public bool activo { get; set; }

        [ForeignKey(nameof(idRol))]
        public Rol? Rol { get; set; }
        public ICollection<PasswordResetToken> PasswordResetTokens { get; set; }
       = new List<PasswordResetToken>();
    }
}