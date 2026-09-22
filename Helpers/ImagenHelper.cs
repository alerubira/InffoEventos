using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.PixelFormats;
using InffoEventos.Constants;
using InffoEventos.Models;
using InffoEventos.Enums;

namespace InffoEventos.Helpers;

/*public enum TipoImagen
{
    Perfil,
    Banner
}*/

public static class ImagenHelper
{
    private const long TAMANIO_MAXIMO = 2 * 1024 * 1024; // 2 MB

   public static async Task<ResultadoOperacion<string>> GuardarImagenAsync(
    IFormFile? archivo,
    string carpetaRelativa,
    string nombreBase,
    TipoImagen tipoImagen)
{
    if (archivo == null || archivo.Length == 0)
        return ResultadoOperacion<string>.Fail("No se recibió ninguna imagen.");

    var validacion = ValidarImagen(archivo);

    if (!validacion.Exito)
        return ResultadoOperacion<string>.Fail(validacion.Mensaje!);

    try
    {
        ObtenerConfiguracion(
            tipoImagen,
            out int ancho,
            out int alto,
            out int calidad);

        var carpeta = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            carpetaRelativa);

        if (!Directory.Exists(carpeta))
            Directory.CreateDirectory(carpeta);

        var nombreArchivo = $"{nombreBase}.jpg";

        var rutaCompleta = Path.Combine(
            carpeta,
            nombreArchivo);

        using var stream = archivo.OpenReadStream();
        using var image = await Image.LoadAsync(stream);

        // -----------------------------------------
        // FONDO
        // -----------------------------------------

        using var fondo = image.CloneAs<Rgba32>();

        fondo.Mutate(x =>
        {
            x.Resize(new ResizeOptions
            {
                Size = new Size(ancho, alto),
                Mode = ResizeMode.Crop
            });

            x.GaussianBlur(20);
            x.Brightness(1.15f);
        });

        // -----------------------------------------
        // IMAGEN PRINCIPAL
        // -----------------------------------------

        using var principal = image.CloneAs<Rgba32>();

        principal.Mutate(x =>
        {
            x.Resize(new ResizeOptions
            {
                Size = new Size(ancho, alto),
                Mode = ResizeMode.Pad,
                PadColor = Color.Transparent
            });
        });

        // -----------------------------------------
        // COLOCAR IMAGEN PRINCIPAL
        // SOBRE EL FONDO
        // -----------------------------------------

        fondo.Mutate(x =>
        {
            x.DrawImage(principal, 1f);
        });

        // -----------------------------------------
        // GUARDAR
        // -----------------------------------------

        await fondo.SaveAsync(
            rutaCompleta,
            new JpegEncoder
            {
                Quality = calidad
            });

        return ResultadoOperacion<string>.Ok(
            $"/{carpetaRelativa}/{nombreArchivo}");
    }
    catch
    {
        return ResultadoOperacion<string>.Fail(
            "Ocurrió un error al guardar la imagen.");
    }
}
    public static ResultadoOperacion EliminarImagen(string? ruta)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return ResultadoOperacion.Ok();

            if (ruta == Rutas.IMG_BANNER_PRODUCTORA_DEFAULT|| ruta == Rutas.IMG_BANNER_AUSPICIANTE_DEFAULT || ruta == Rutas.IMG_BANNER_EVENTO_DEFAULT)
                return ResultadoOperacion.Ok();

            var rutaArchivo = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                ruta.TrimStart('/'));

            if (File.Exists(rutaArchivo))
                File.Delete(rutaArchivo);

            return ResultadoOperacion.Ok();
        }
        catch
        {
            return ResultadoOperacion.Fail(
                "No fue posible eliminar la imagen.");
        }
    }

    public static async Task<ResultadoOperacion<string>> ReemplazarImagenAsync(
        IFormFile nuevaImagen,
        string? rutaActual,
        string carpetaRelativa,
        string nombreBase,
        TipoImagen tipoImagen)
    {
        if (!string.IsNullOrWhiteSpace(rutaActual))
        {
            var resultadoEliminar = EliminarImagen(rutaActual);

            if (!resultadoEliminar.Exito)
                return ResultadoOperacion<string>.Fail(
                    resultadoEliminar.Mensaje!);
        }

        return await GuardarImagenAsync(
            nuevaImagen,
            carpetaRelativa,
            nombreBase,
            tipoImagen);
    }

    public static async Task<ResultadoOperacion<string>> ActualizarImagenAsync(
        string? imagenActual,
        IFormFile? archivo,
        string carpetaRelativa,
        string nombreBase,
        TipoImagen tipoImagen,
        string? rutaDefault = null)
    {
        if (archivo == null || archivo.Length == 0)
        {
            return ResultadoOperacion<string>.Ok(
                imagenActual ?? rutaDefault ?? string.Empty);
        }

        var resultadoGuardar = await GuardarImagenAsync(
            archivo,
            carpetaRelativa,
            nombreBase,
            tipoImagen);

        if (!resultadoGuardar.Exito)
            return resultadoGuardar;

       if (!string.IsNullOrWhiteSpace(imagenActual) &&
                imagenActual != rutaDefault &&
                imagenActual != resultadoGuardar.Datos)
            {
                EliminarImagen(imagenActual);
            }

        return resultadoGuardar;
    }

    public static ResultadoOperacion ValidarImagen(
        IFormFile? archivo)
    {
        if (archivo == null || archivo.Length == 0)
            return ResultadoOperacion.Ok();

        if (archivo.Length > TAMANIO_MAXIMO)
        {
            return ResultadoOperacion.Fail(
                "La imagen no puede superar los 2 MB.");
        }

        var tiposPermitidos = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!tiposPermitidos.Contains(archivo.ContentType))
        {
            return ResultadoOperacion.Fail(
                "Formato de imagen no válido. Solo JPG, PNG o WEBP.");
        }

        return ResultadoOperacion.Ok();
    }

    private static void ObtenerConfiguracion(
        TipoImagen tipoImagen,
        out int ancho,
        out int alto,
        out int calidad)
    {
        switch (tipoImagen)
        {
            case TipoImagen.Perfil:
                ancho = 300;
                alto = 300;
                calidad = 75;
                break;
            case TipoImagen.BannerProductora:
                ancho = 1200;
                alto = 400;
                calidad = 80;
                break;

            case TipoImagen.BannerEvento:
                ancho = 1600;
                alto = 900;
                calidad = 85;
                break;
            case TipoImagen.BannerAuspiciante:
                ancho = 600;
                alto = 200;
                calidad = 80;
                break; 
            default:
                ancho = 800;
                alto = 600;
                calidad = 75;
                break;       
        }
    }
}