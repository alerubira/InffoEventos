using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{
    public class UsuarioEditarVM
    {
         [Required]
        public int IdUsuario { get; set; }
        
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido.")]
        [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
        public string? Telefono { get; set; }

        [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
        public string? NombreOrganizacion { get; set; }
    }
}