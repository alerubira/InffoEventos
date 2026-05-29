using System.ComponentModel.DataAnnotations;
using InffoEventos.Constants;
namespace InffoEventos.ViewModels
{
    public class UsuarioEditarPasswordVM
    {
        [Required]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = RequerimientosClaves.PasswordObligatorio)]
        [DataType(DataType.Password)]
        public string PasswordActual { get; set; } = string.Empty;

        [Required(ErrorMessage = RequerimientosClaves.PasswordObligatorio)]
        [DataType(DataType.Password)]
        [StringLength(
            RequerimientosClaves.LongitudMaximaPassword,
            MinimumLength = RequerimientosClaves.LongitudMinimaPassword,
            ErrorMessage = RequerimientosClaves.RequerimientosPasword)]
        public string NuevaPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = RequerimientosClaves.PasswordObligatorio)]
        [DataType(DataType.Password)]
        [Compare(
            "NuevaPassword",
            ErrorMessage = RequerimientosClaves.PasswordNoCoinciden)]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}