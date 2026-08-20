using System.ComponentModel.DataAnnotations;
using InffoEventos.Models;

namespace InffoEventos.ViewModels
{
    public class CrearDenunciaVM
    {
        [Required]
        public int idEvento { get; set; }

        [Required(ErrorMessage = "El tipo de denuncia es obligatorio.")]
        public int idTipoDenuncia { get; set; }

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido.")]
        [StringLength(150)]
        public string emailDenunciante { get; set; } = string.Empty;

        [StringLength(150)]
        public string? descripcion { get; set; }
        public string? nombreEvento { get; set; }
        public IEnumerable<TipoDenuncia> TiposDenuncia { get; set; }
        = new List<TipoDenuncia>();
    }
}