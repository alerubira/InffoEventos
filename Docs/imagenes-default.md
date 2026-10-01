# Imágenes por Defecto

## Objetivo

Se incorporó la gestión de imágenes por defecto para los distintos tipos de entidades del sistema, permitiendo mostrar una imagen de respaldo cuando el usuario aún no ha cargado una imagen personalizada.

Las imágenes por defecto son archivos físicos almacenados en `wwwroot` y no requieren registros en la base de datos.

Actualmente, la administración permite consultar, crear y reemplazar las imágenes por defecto desde el panel de administración.

## Tipos soportados

Actualmente se soportan los siguientes tipos:

* Perfil
* Banner de Evento
* Banner de Productora
* Banner de Auspiciante

Los tipos están definidos en el enum `TipoImagen`.

```csharp
public enum TipoImagen
{
    Perfil = 1,
    BannerEvento = 2,
    BannerProductora = 3,
    BannerAuspiciante = 4
}
```

## Estructura de archivos

Las imágenes por defecto se almacenan en:

```text
wwwroot/img_defaults
```

Archivos utilizados actualmente:

```text
perfil-default.jpg
banner_productora-default.jpg
banner_evento-default.jpg
banner_auspiciante-default.jpg
```

## Constantes de rutas

Las rutas de las imágenes por defecto se centralizan en la clase `Rutas`.

Las constantes contienen la ruta relativa al directorio `wwwroot` y no comienzan con `/`.

Ejemplo:

```csharp
public const string IMG_PERFIL_DEFAULT =
    "img_defaults/perfil-default.jpg";

public const string IMG_BANNER_PRODUCTORA_DEFAULT =
    "img_defaults/banner_productora-default.jpg";

public const string IMG_BANNER_EVENTO_DEFAULT =
    "img_defaults/banner_evento-default.jpg";

public const string IMG_BANNER_AUSPICIANTE_DEFAULT =
    "img_defaults/banner_auspiciante-default.jpg";
```

## Mostrar las imágenes

Cuando una ruta almacenada en las constantes debe utilizarse como URL pública, se agrega `/` al comienzo.

Ejemplo:

```csharp
public string BannerMostrar =>
    string.IsNullOrEmpty(Banner)
        ? $"/{Rutas.IMG_BANNER_PRODUCTORA_DEFAULT}"
        : Banner;
```

De esta manera, la ruta física:

```text
img_defaults/banner_productora-default.jpg
```

se transforma en una URL pública:

```text
/img_defaults/banner_productora-default.jpg
```

La barra inicial se agrega únicamente al momento de generar la URL pública.

## Constantes de nombres

Los nombres de archivo utilizados durante la carga se centralizan en `NombresArchivos`.

Ejemplo:

```csharp
public const string IMG_BANNER_EVENTO_DEFAULT =
    "banner_evento-default";
```

Esto permite mantener separados:

* La ruta donde se almacena el archivo.
* El nombre utilizado para generar el archivo.
* La URL pública utilizada para mostrarlo.

## ViewModels

Para la carga y reemplazo de una imagen se utiliza:

```csharp
ImagenPorDefectoViewModel
```

Este ViewModel contiene:

```csharp
public TipoImagen TipoImagen { get; set; }

public IFormFile Imagen { get; set; } = null!;

public string? RutaActual { get; set; }
```

Para el listado de imágenes se utiliza:

```csharp
ImagenPorDefectoItemVM
```

que contiene la información necesaria para mostrar cada tipo de imagen:

```csharp
public TipoImagen TipoImagen { get; set; }

public string Nombre { get; set; } = string.Empty;

public string Ruta { get; set; } = string.Empty;
```

## Lista centralizada de imágenes

Los tipos de imágenes disponibles y sus respectivas rutas se centralizan en:

```csharp
ImagenesPorDefecto
```

ubicada en `ClasesCentralizada`.

Ejemplo:

```csharp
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
```

Esto permite mantener la configuración en un único lugar y facilita la incorporación futura de nuevos tipos de imágenes por defecto.

## Administración

La gestión se realiza mediante `ImagenPorDefectoController`, protegido mediante la política:

```csharp
[Authorize(Policy = "Administrador")]
```

El `Index` utiliza la lista centralizada de `ImagenesPorDefecto.Lista` para mostrar los tipos disponibles.

Desde el listado se puede:

* Crear una imagen por defecto.
* Editar/reemplazar una imagen existente.

## Creación y edición

Se reutiliza la misma vista para crear y editar imágenes.

El comportamiento se determina mediante:

```csharp
ViewBag.EsEdicion
```

Cuando se crea una imagen:

```text
ViewBag.EsEdicion = false
```

se permite seleccionar el tipo de imagen.

Cuando se edita:

```text
ViewBag.EsEdicion = true
```

el tipo de imagen queda determinado por el elemento seleccionado y se muestra la imagen actual cuando corresponde.

La edición reutiliza el mismo formulario de carga, evitando duplicar vistas.

## Carga de imágenes por defecto

La carga reutiliza la infraestructura existente de `ImagenHelper`.

Servicio:

```csharp
var resultado = await ImagenHelper.ReemplazarImagenAsync(
    model.Imagen,
    ObtenerRutaActual(model.TipoImagen),
    ObtenerRutaCarpeta(model.TipoImagen),
    ObtenerNombreArchivo(model.TipoImagen),
    model.TipoImagen);

return resultado;
```

## Reemplazo de imágenes por defecto

Cuando se vuelve a cargar una imagen por defecto para un mismo tipo, se utiliza el mismo nombre de archivo para sobrescribir la versión anterior.

Esto evita:

* Archivos duplicados.
* Acumulación de imágenes obsoletas.
* Referencias innecesarias a archivos anteriores.

La creación y edición utilizan la misma infraestructura de reemplazo.

## Ausencia de una imagen

Las imágenes por defecto no se almacenan en la base de datos.

Si una imagen física todavía no existe, el sistema puede mantener igualmente definida su ruta correspondiente. La administración permite posteriormente crear o reemplazar la imagen utilizando el mismo tipo.

No se realiza una comprobación adicional de existencia del archivo desde el listado.

## Recursos gráficos incorporados

Se añadieron banners por defecto personalizados para:

### Evento

Mensaje principal:

```text
Personaliza tu evento
```

Descripción:

```text
Agrega una imagen de portada para destacar tu evento.
```

### Auspiciante

Mensaje principal:

```text
Personaliza tu auspiciante
```

Descripción:

```text
Agrega una imagen de portada para destacar tu auspiciante.
```

Ambos mantienen la misma línea visual utilizada para los banners de organización/productora, garantizando consistencia estética en toda la plataforma.
