namespace InffoEventos.DTOs
{
    public class NotificacionTiempoRealDTO
    {
        public string? Titulo { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
