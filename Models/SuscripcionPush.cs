using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    [Table("suscripcion_push")]
    public class SuscripcionPush
    {
        [Key]
        [Column("id_suscripcion_push")]
        public int idSuscripcionPush { get; set; }

        [Required]
        [Column("id_suscriptor")]
        public int idSuscriptor { get; set; }

        [Required]
        public string endpoint { get; set; } = string.Empty;

        [Required]
        public string p256dh { get; set; } = string.Empty;

        [Required]
        public string auth { get; set; } = string.Empty;

        [ForeignKey(nameof(idSuscriptor))]
        public Suscriptor? Suscriptor { get; set; }
    }
}