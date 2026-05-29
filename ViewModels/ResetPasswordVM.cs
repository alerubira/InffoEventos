using System.ComponentModel.DataAnnotations;
using InffoEventos.Constants;

namespace InffoEventos.ViewModels
{
    public class ResetPasswordVM
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = RequerimientosClaves.PasswordObligatorio)]
        [DataType(DataType.Password)]
        [StringLength(
            RequerimientosClaves.LongitudMaximaPassword,
            MinimumLength = RequerimientosClaves.LongitudMinimaPassword,
            ErrorMessage = RequerimientosClaves.RequerimientosPasword)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = RequerimientosClaves.PasswordObligatorio)]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = RequerimientosClaves.PasswordNoCoinciden)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}