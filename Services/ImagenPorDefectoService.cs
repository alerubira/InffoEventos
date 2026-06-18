using InffoEventos.Constants;
using InffoEventos.Models;
using InffoEventos.Helpers;
using InffoEventos.Enums;
using InffoEventos.ViewModels;

namespace InffoEventos.Services
{
    public class ImagenPorDefectoService : IImagenPorDefectoService
    {

        public ImagenPorDefectoService()
        {
          
        }
        public async Task<ResultadoOperacion> CrearImagenPorDefecto(ImagenPorDefectoViewModel model)
        {
           var resultado = await ImagenHelper.ReemplazarImagenAsync(
                model.Imagen,
                ObtenerRutaActual(model.TipoImagen),
                ObtenerRutaCarpeta(model.TipoImagen),
                ObtenerNombreArchivo(model.TipoImagen),
                model.TipoImagen);
            return resultado;
        }
        public async Task<ResultadoOperacion> ActualizarImagenPorDefecto(ImagenPorDefectoViewModel model)
        {
            var resultado = await ImagenHelper.GuardarImagenAsync(
                model.Imagen,
                ObtenerRutaCarpeta(model.TipoImagen),
                ObtenerNombreArchivo(model.TipoImagen),
                model.TipoImagen);

            return resultado;
        }


    private static string ObtenerRutaCarpeta(
        TipoImagen tipoImagen)
        {
            return Rutas.IMG_DEFAULTS;
        }

    private static string ObtenerNombreArchivo(TipoImagen tipoImagen)
    {
        return tipoImagen switch
        {
            TipoImagen.Perfil => NombresArchivos.IMG_PERFIL_DEFAULT,
            TipoImagen.BannerProductora => NombresArchivos.IMG_BANNER_PRODUCTORA_DEFAULT,
            TipoImagen.BannerEvento => NombresArchivos.IMG_BANNER_EVENTO_DEFAULT,
            TipoImagen.BannerAuspiciante => NombresArchivos.IMG_BANNER_AUSPICIANTE_DEFAULT,
            _ => throw new ArgumentOutOfRangeException(nameof(tipoImagen))
        };
    }
    private static string ObtenerRutaActual(
    TipoImagen tipoImagen)
        {
            return tipoImagen switch
            {
                TipoImagen.Perfil =>
                    Rutas.IMG_PERFIL_DEFAULT,

                TipoImagen.BannerProductora =>
                    Rutas.IMG_BANNER_PRODUCTORA_DEFAULT,

                TipoImagen.BannerEvento =>
                    Rutas.IMG_BANNER_EVENTO_DEFAULT,

                TipoImagen.BannerAuspiciante =>
                    Rutas.IMG_BANNER_AUSPICIANTE_DEFAULT,

                _ => throw new ArgumentOutOfRangeException(nameof(tipoImagen))
            };
        }
    }
}