using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InffoEventos.Models;
namespace InffoEventos.Models
{
[Table("auspiciante")]
public class Auspiciante
{
    [Key]
    [Column("id_auspiciante")]
    public int idAuspiciante { get; set; }

    [Column("id_evento")]
    public int idEvento { get; set; }

    [Column("nombre")]
    [StringLength(150)]
    public string nombre { get; set; } = string.Empty;

    [Column("datos_complementarios")]
    [StringLength(150)]
    public string? datosComplementarios { get; set; }

    [Column("imagen")]
    [StringLength(150)]
    public string? imagen { get; set; }

    [ForeignKey(nameof(idEvento))]
    public Evento? Evento { get; set; }
}
}