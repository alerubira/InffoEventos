using InffoEventos.Models;
using InffoEventos.ViewModels;
using InffoEventos.Enums;
public interface IImagenPorDefectoService
{
    //Task<ResultadoOperacion<ImagenPorDefectoViewModel?>> ObtenerImagenPorDefectoVM(TipoImagen tipoImagen);
    Task<ResultadoOperacion> CrearImagenPorDefecto(ImagenPorDefectoViewModel model);
    Task<ResultadoOperacion> ActualizarImagenPorDefecto(ImagenPorDefectoViewModel model);
}
