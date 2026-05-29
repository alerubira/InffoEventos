using System.ComponentModel.DataAnnotations;
using InffoEventos.Constants;

namespace InffoEventos.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = RequerimientosClaves.PasswordObligatorio)]
        [DataType(DataType.Password)]
        [StringLength(
            RequerimientosClaves.LongitudMaximaPassword,
            MinimumLength = RequerimientosClaves.LongitudMinimaPassword,
            ErrorMessage = RequerimientosClaves.RequerimientosPasword)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = RequerimientosClaves.PasswordObligatorio)]
        [DataType(DataType.Password)]
        [Compare(
            "Password",
            ErrorMessage = RequerimientosClaves.PasswordNoCoinciden)]
        public string ConfirmPassword { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Telefono { get; set; }

        [StringLength(150)]
        public string? NombreOrganizacion { get; set; }
    }
}