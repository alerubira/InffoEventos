using InffoEventos.DTOs;
namespace InffoEventos.ViewModels
{
    public class HomeIndexVM
    {
        public List<EventoCardVM> Eventos { get; set; } = new();
        // Tipos disponibles para el filtro
        public List<TipoEventoFiltroVM> TiposEvento { get; set; } = new();
        public List<ProvinciaDTO> Provincias { get; set; } = new();
        public List<LocalidadDTO> Localidades { get; set; } = new();
       public string MensajeEventos { get; set; } = string.Empty;
        public DateTime? Fecha { get; set; }
    }
}