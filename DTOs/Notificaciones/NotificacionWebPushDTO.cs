namespace InffoEventos.DTOs
{
    public class NotificacionWebPushDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string? Imagen { get; set; }
        public string? Url { get; set; }
    }
}