# Imágenes por Defecto

## Objetivo

Se incorporó la gestión de imágenes por defecto para los distintos tipos de entidades del sistema, permitiendo mostrar una imagen de respaldo cuando el usuario aún no ha cargado una personalizada.

## Tipos soportados

* Perfil
* Banner de Productora/Organización
* Banner de Evento
* Banner de Auspiciante

## Estructura de archivos

Las imágenes por defecto se almacenan en:

```text
wwwroot/img_defaults
```

Archivos utilizados:

```text
perfil-default.jpg
banner_productora-default.jpg
banner_evento-default.jpg
banner_auspiciante-default.jpg
```

## Constantes de rutas

Las rutas públicas no deben comenzar con `/` para evitar problemas en la carga.

Ejemplo:

```csharp
public const string IMG_PERFIL_DEFAULT =
    "img/defaults/perfil-default.jpg";
```
## Para mostrar de agrega la barra /
Ejemplo
public string BannerMostrar =>
        string.IsNullOrEmpty(Banner)
            ? $"/{Rutas.IMG_BANNER_PRODUCTORA_DEFAULT}"
            : Banner;
        

## Constantes de nombres

Los nombres de archivo se centralizan en `NombresArchivos`.

Ejemplo:

```csharp
public const string IMG_BANNER_EVENTO_DEFAULT =
    "banner_evento-default";
```

## Carga de imágenes por defecto

La carga reutiliza la infraestructura existente de `ImagenHelper`.

Servicio:

```csharp
 {
           var resultado = await ImagenHelper.ReemplazarImagenAsync(
                model.Imagen,
                ObtenerRutaActual(model.TipoImagen),
                ObtenerRutaCarpeta(model.TipoImagen),
                ObtenerNombreArchivo(model.TipoImagen),
                model.TipoImagen);
            return resultado;
        }
```

## Reemplazo de imágenes por defecto

Cuando se vuelve a cargar una imagen por defecto para un mismo tipo, se utiliza el mismo nombre de archivo para sobrescribir la versión anterior.

Esto evita:

* Archivos duplicados.
* Acumulación de imágenes obsoletas.
* Referencias rotas en la aplicación.

## Corrección realizada

Se detectó que las constantes de rutas públicas no incluían la barra inicial (`/`).

Incorrecto:

```csharp
img/defaults/banner_evento-default.jpg
```

Correcto:

```csharp
/img/defaults/banner_evento-default.jpg
```

Sin la barra inicial el navegador interpretaba la URL como relativa a la página actual, provocando que las imágenes por defecto no se visualizaran correctamente.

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
