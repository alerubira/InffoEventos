using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{
    public class SuscripcionEventoVM
    {
        [Required]
        public int IdEvento { get; set; }

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresá un email válido.")]
        public string Email { get; set; } = string.Empty;

        public string NombreEvento { get; set; } = string.Empty;

        public string SlugEvento { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;

        public string P256dh { get; set; } = string.Empty;

        public string Auth { get; set; } = string.Empty;
    }
}
