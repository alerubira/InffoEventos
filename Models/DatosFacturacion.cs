using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InffoEventos.Models;
namespace InffoEventos.Models
{
[Table("datos_facturacion")]
public class DatosFacturacion
{
    [Key]
    [Column("id_datos_facturacion")]
    public int idDatosFacturacion { get; set; }
    [Required]
    [Column("razon_social")]
    [StringLength(30)]
    public string razonSocial { get; set; } = string.Empty;
    [Required]
    [Column("cuit_cuil")]
    [StringLength(13)]
    public string cuitCuil { get; set; } = string.Empty;
    [Required]
    [Column("domicilio_fiscal")]
    [StringLength(30)]
    public string domicilioFiscal { get; set; } =string.Empty;
    [Required]

    [Column("condicion_iva")]
    [StringLength(30)]
    public string condicionIva { get; set; } = string.Empty;
    [Required]

    [Column("tipo_comprobante")]
    [StringLength(10)]
    public string tipoComprobante { get; set; } = string.Empty;
}
}