using System.ComponentModel.DataAnnotations;

namespace InffoEventos.ViewModels
{
    public class ConfirmarSuscripcionVM
    {
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá el código de verificación.")]
        [RegularExpression("^[0-9]{6}$", ErrorMessage = "El código debe tener 6 dígitos.")]
        public string Codigo { get; set; } = string.Empty;
    }
}
