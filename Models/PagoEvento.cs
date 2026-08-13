using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InffoEventos.Enums;

namespace InffoEventos.Models
{
    [Table("pago_evento")]
    public class PagoEvento
    {
        [Key]
        [Display(Name = "Código Interno")]
        [Column("id_pago")]
        public int idPago { get; set; }

        [Required]
        [Column("id_evento")]
        public int idEvento { get; set; }

        [Required]
        [Column("id_tipo_pago")]
        public int idTipoPago { get; set; }

        [Column("id_promocion")]
        public int? idPromocion { get; set; }

        [Required]
        [Display(Name = "Fecha del Pago")]
        [Column("fecha_pago")]
        public DateTime fechaPago { get; set; }

        [Required]
        [Column("importe_original", TypeName = "decimal(10,2)")]
        public decimal importeOriginal { get; set; }

        [Required]
        [Column("importe_descuento", TypeName = "decimal(10,2)")]
        public decimal importeDescuento { get; set; }

        [Required]
        [Display(Name = "Importe Final")]
        [Column("importe_final", TypeName = "decimal(10,2)")]
        public decimal importeFinal { get; set; }
        
        [Column("factura")]
        [Display(Name = "Requiere Factura")]
        public bool factura{get;set;} = false;
        
        [Column("factura_entregada")]
        [Display(Name = "Factura Entregada")]
        public bool facturaEntregada{get;set;}=false;

        [Required]
        [Column("estado_pago")]
        [Display(Name = "Estado del Pago")]
        public EstadoPago estadoPago { get; set; }

        [Column("proveedor_pago")]
        [StringLength(50)]
        public string? proveedorPago { get; set; }

        [Column("referencia_externa")]
        [StringLength(255)]
        public string? referenciaExterna { get; set; }
        [Column("id_datos_facturacion")]
        public int? idDatosFacturacion { get; set; }

        #region Relaciones

        [ForeignKey(nameof(idEvento))]
        public Evento? Evento { get; set; }

        [ForeignKey(nameof(idTipoPago))]
        public TipoPagoEvento? TipoPagoEvento { get; set; }

        [ForeignKey(nameof(idPromocion))]
        public Promocion? Promocion { get; set; }
        [ForeignKey(nameof(idDatosFacturacion))]
        public DatosFacturacion? DatosFacturacion { get; set; }
        [NotMapped]
        public string? CodigoPromocion { get; set; }
        


        #endregion
    }
}