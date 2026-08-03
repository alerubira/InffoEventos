namespace InffoEventos.ViewModels
{
public class EventoCardVM
{
    public int IdEvento { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? ImagenPrincipal { get; set; }

    public DateTime FechaEvento { get; set; }

    public string TipoEvento { get; set; } = string.Empty;

    public string Ubicacion { get; set; } = string.Empty;

    public decimal? PrecioEntrada { get; set; }
}
}