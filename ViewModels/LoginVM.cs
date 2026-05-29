using System.ComponentModel.DataAnnotations;
using InffoEventos.Constants;

namespace InffoEventos.ViewModels
{
    public class LoginVM
    {
         [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [StringLength(
            RequerimientosClaves.LongitudMaximaPassword,
            MinimumLength = RequerimientosClaves.LongitudMinimaPassword,
            ErrorMessage = RequerimientosClaves.RequerimientosPasword)]
        public string Password { get; set; } = string.Empty;
    }
}        