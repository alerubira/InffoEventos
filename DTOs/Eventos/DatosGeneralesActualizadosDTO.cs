public class DatosGeneralesActualizadosDTO
{
    public string Titulo { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public DateTime? FechaEvento { get; set; }
    public TimeSpan? HoraEvento { get; set; }
    public decimal? PrecioEntrada { get; set; }
    public int IdTipoEvento { get; set; }
    public string TipoEvento { get; set;}= string.Empty;
}