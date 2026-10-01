using InffoEventos.Enums;
using InffoEventos.ViewModels;

namespace InffoEventos.ClasesCentralizada
{
    public static class ImagenesPorDefecto
    {
        public static List<ImagenPorDefectoItemVM> Lista => new()
        {
            new()
            {
                TipoImagen = TipoImagen.Perfil,
                Nombre = "Perfil",
                Ruta = Rutas.IMG_PERFIL_DEFAULT
            },
            new()
            {
                TipoImagen = TipoImagen.BannerEvento,
                Nombre = "Banner de Evento",
                Ruta = Rutas.IMG_BANNER_EVENTO_DEFAULT
            },
            new()
            {
                TipoImagen = TipoImagen.BannerProductora,
                Nombre = "Banner de Productora",
                Ruta = Rutas.IMG_BANNER_PRODUCTORA_DEFAULT
            },
            new()
            {
                TipoImagen = TipoImagen.BannerAuspiciante,
                Nombre = "Banner de Auspiciante",
                Ruta = Rutas.IMG_BANNER_AUSPICIANTE_DEFAULT
            }
        };
    }
}
