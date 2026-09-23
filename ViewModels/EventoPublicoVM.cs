using InffoEventos.ViewModels;
namespace InffoEventos.ViewModels
{
        public class EventoPublicoVM
    {
        public int IdEvento { get; set; }
        public string Titulo { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public string? ImagenPrincipal { get; set; }

        public string? Descripcion { get; set; }

        public DateTime FechaEvento { get; set; }

        public TimeSpan? HoraEvento { get; set; }

        public decimal? PrecioEntrada { get; set; }

        public string? LugarVenta { get; set; }

        public string? ReglasIngreso { get; set; }

        public string? Accesibilidad { get; set; }

        public string? InformacionContacto { get; set; }

        public string? RedesSociales { get; set; }

        public string? SitioWeb { get; set; }

        public string TipoEvento { get; set; } = string.Empty;
        public UsuarioDetalleVM Usuario { get; set; } = new();
        public UbicacionPublicaVM Ubicacion { get; set; } = new();
        
        public List<AuspiciantePublicoVM> Auspiciantes { get; set; } = new();

        public List<NotificacionPublicaVM> Notificaciones { get; set; } = new();
    }
}

