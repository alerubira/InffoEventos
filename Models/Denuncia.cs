using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InffoEventos.Models;
namespace InffoEventos.Models
{
[Table("denuncia")]
public class Denuncia
{
    [Key]
    [Column("id_denuncia")]
    public int idDenuncia { get; set; }

    [Column("id_evento")]
    public int idEvento { get; set; }

    [Column("id_tipo_denuncia")]
    public int idTipoDenuncia { get; set; }

    [Column("email_denunciante")]
    [StringLength(150)]
    public string emailDenunciante { get; set; } = string.Empty;

    [Column("descripcion")]
    [StringLength(150)]
    public string? descripcion { get; set; }

    [Column("fecha")]
    public DateTime fecha { get; set; }

    [Column("activa")]
    public bool activa { get; set; }

    [ForeignKey(nameof(idTipoDenuncia))]
    public TipoDenuncia? TipoDenuncia { get; set; }

    [ForeignKey(nameof(idEvento))]
    public Evento? Evento { get; set; }
}
}