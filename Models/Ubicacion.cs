using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    [Table("ubicacion")]
    public class Ubicacion
    {
        [Key]
        [Column("id_ubicacion")]
        [Display(Name = "ID de la ubicación")]
        public int idUbicacion { get; set; }

        [Required(ErrorMessage = "El nombre del lugar es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre del lugar no puede superar los 150 caracteres.")]
        [Column("nombre_lugar")]
        [Display(Name = "Nombre del lugar")]
        public string nombreLugar { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(255, ErrorMessage = "La dirección no puede superar los 255 caracteres.")]
        [Column("direccion")]
        [Display(Name = "Dirección")]
        public string direccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ciudad es obligatoria.")]
        [StringLength(100, ErrorMessage = "La ciudad no puede superar los 100 caracteres.")]
        [Column("ciudad")]
        [Display(Name = "Ciudad")]
        public string ciudad { get; set; } = string.Empty;

        [Required(ErrorMessage = "La provincia es obligatoria.")]
        [StringLength(100, ErrorMessage = "La provincia no puede superar los 100 caracteres.")]
        [Column("provincia")]
        [Display(Name = "Provincia")]
        public string provincia { get; set; } = string.Empty;

        [Required(ErrorMessage = "El país es obligatorio.")]
        [StringLength(100, ErrorMessage = "El país no puede superar los 100 caracteres.")]
        [Column("pais")]
        [Display(Name = "País")]
        public string pais { get; set; } = string.Empty;

        [Column("latitud", TypeName = "decimal(10,7)")]
        [Display(Name = "Latitud")]
        public decimal? latitud { get; set; }

        [Column("longitud", TypeName = "decimal(10,7)")]
        [Display(Name = "Longitud")]
        public decimal? longitud { get; set; }

        #region Relaciones

        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();

        #endregion
    }
}