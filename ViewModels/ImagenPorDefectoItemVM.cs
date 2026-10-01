using InffoEventos.Enums;
namespace InffoEventos.ViewModels
{
    public class ImagenPorDefectoItemVM
{
    public TipoImagen TipoImagen { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ruta { get; set; } = string.Empty;
}
}