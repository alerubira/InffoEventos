using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InffoEventos.Enums;

namespace InffoEventos.Models
{
    [Table("evento")]
    public class Evento
    {
        [Key]
        [Column("id_evento")]
        [Display(Name = "Codigo Interno")]
        public int idEvento { get; set; }

        
        [Column("id_usuario")]
        public int idUsuario { get; set; }

        [Column("id_tipo_evento")]
        public int idTipoEvento { get; set; }

        [Column("id_ubicacion")]
        public int idUbicacion { get; set; }

        [Column("titulo")]
        [StringLength(150)]
        [Display(Name = "Titulo")]
        public string titulo { get; set; } = string.Empty;

        [Column("slug")]
        [StringLength(255)]
        public string slug { get; set; } = string.Empty;

        [Column("precio_entrada", TypeName = "decimal(10,2)")]
        public decimal? precioEntrada { get; set; }

        [Column("lugar_venta")]
        [StringLength(1000)]
        public string? lugarVenta { get; set; }

        [Column("descripcion")]
        [StringLength(5000)]
        public string? descripcion { get; set; }

        [Column("imagen_principal")]
        [StringLength(255)]
        public string? imagenPrincipal { get; set; }

        [Column("reglas_ingreso")]
        [StringLength(1000)]
        public string? reglasIngreso { get; set; }

        [Column("accesibilidad")]
         [StringLength(1000)]
        public string? accesibilidad { get; set; }

        [Column("informacion_contacto")]
        [StringLength(255)]
        public string? informacionContacto { get; set; }
        [Column("redes_sociales")]
        [StringLength(255)]
        public string? redesSociales { get; set; }
        [Column("sitio_web")]
        [StringLength(255)]
        public string? sitioWeb { get; set; }

        [Column("fecha_evento")]
        [Display(Name = "Fecha del Evento")]
        public DateTime fechaEvento { get; set; }

        [Column("hora_evento")]
        public TimeSpan? horaEvento { get; set; }

        [Column("fecha_inicio_publicacion")]
         [Display(Name = "Fecha de inicio ")]
        public DateTime? fechaInicioPublicacion { get; set; }

        [Column("fecha_fin_publicacion")]
         [Display(Name = "Fecha de finalizacion")]
        public DateTime? fechaFinPublicacion { get; set; }

        [Column("estado_evento")]
        [Display(Name = "Estado del Evento")]
        public EstadoEvento estadoEvento { get; set; }
       [NotMapped]
       public string? enlace { get; set; }

        #region Relaciones

        [ForeignKey(nameof(idUsuario))]
        public Usuario? Usuario { get; set; }

        [ForeignKey(nameof(idTipoEvento))]
        public TipoEvento? TipoEvento { get; set; }

        [ForeignKey(nameof(idUbicacion))]
        public Ubicacion? Ubicacion { get; set; }

        public ICollection<PagoEvento> PagosEvento { get; set; } = new List<PagoEvento>();
        public ICollection<Auspiciante> Auspiciantes { get; set; }
       = new List<Auspiciante>();
       public ICollection<Notificacion> Notificaciones { get; set; }
      = new List<Notificacion>();

        #endregion
    }
}