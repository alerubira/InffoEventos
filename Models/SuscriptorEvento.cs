using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    [Table("suscriptor_evento")]
    public class SuscriptorEvento
    {
        [Key]
        [Column("id_suscriptor_evento")]
        public int idSuscriptorEvento { get; set; }

        [Required]
        [Column("id_suscriptor")]
        public int idSuscriptor { get; set; }

        [Required]
        [Column("id_evento")]
        public int idEvento { get; set; }

        [ForeignKey(nameof(idSuscriptor))]
        public Suscriptor? Suscriptor { get; set; }

        [ForeignKey(nameof(idEvento))]
        public Evento? Evento { get; set; }
    }
}