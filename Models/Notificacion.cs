
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace InffoEventos.Models
{
    [Table("notificacion")]
    public class Notificacion
    {
        [Key]
        [Column("id_notificacion")]
        public int idNotificacion { get; set; }

        [Required]
        [Column("id_evento")]
        public int idEvento { get; set; }

        [Required]
        [StringLength(200)]
        public string mensaje { get; set; } = string.Empty;

        [Required]
        public DateTime fecha { get; set; }

        [ForeignKey(nameof(idEvento))]
        public Evento? Evento { get; set; }
    }
}



