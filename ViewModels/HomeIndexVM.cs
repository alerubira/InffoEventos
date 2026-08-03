namespace InffoEventos.ViewModels
{
    public class HomeIndexVM
    {
        public List<EventoCardVM> Eventos { get; set; } = new();

        // Para el futuro
        public string? Busqueda { get; set; }

        public int? IdTipoEvento { get; set; }

        public int? IdProvincia { get; set; }

        public DateTime? Fecha { get; set; }
    }
}