using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InffoEventos.Models
{
    [Table("suscriptor")]
    public class Suscriptor
    {
        [Key]
        [Column("id_suscriptor")]
        public int idSuscriptor { get; set; }

        [Required]
        [EmailAddress]
        public string email { get; set; } = string.Empty;

        public ICollection<SuscriptorEvento> Suscripciones { get; set; }
            = new List<SuscriptorEvento>();
        public ICollection<SuscripcionPush> SuscripcionesPush { get; set; }
            = new List<SuscripcionPush>();    
    }
}