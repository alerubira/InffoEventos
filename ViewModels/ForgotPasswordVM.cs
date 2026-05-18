using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{
    public class ForgotPasswordVM
    {
        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido")]
        public string Email { get; set; } = string.Empty;
    }
}