# Gestión de Imágenes - InffoEventos

## Resumen

Se implementó una infraestructura centralizada para la gestión de imágenes de usuarios y organizaciones.

La solución permite:

* Validar formatos y tamaños de imágenes.
* Redimensionar automáticamente las imágenes.
* Optimizar el almacenamiento mediante compresión JPEG.
* Centralizar las rutas utilizadas por el sistema.
* Gestionar imágenes de perfil y banners mediante configuraciones específicas.
* Utilizar una imagen de banner predeterminada cuando el usuario aún no ha configurado una portada.

---

# Dependencias

## ImageSharp

Se utiliza la biblioteca **SixLabors.ImageSharp** para el procesamiento de imágenes.

### Instalación

```bash
dotnet add package SixLabors.ImageSharp
```

---

# Estructura de Directorios

```text
wwwroot/
│
├── uploads/
│   ├── perfiles/
│   ├── banners/
│   └── eventos/
│
└── img/
    └── defaults/
        └── banner-default.png
```

---

# Clase Rutas

Archivo:

```text
Constants/Rutas.cs
```

Centraliza las rutas utilizadas por el sistema.

## Constantes disponibles

```csharp
public const string UPLOADS = "uploads";

public const string EVENTOS = "uploads/eventos";

public const string PERFILES = "uploads/perfiles";

public const string BANNERS = "uploads/banners";

public const string IMG_BANNER_DEFAULT =
    "/img/defaults/banner-default.png";
```

---

# TipoImagen

Se incorporó un enumerador para definir configuraciones específicas según el tipo de imagen.

```csharp
public enum TipoImagen
{
    Perfil,
    Banner
}
```

---

# Configuración de Imágenes

Actualmente el sistema soporta:

## Perfil

```text
Dimensiones máximas: 300x300
Calidad JPEG: 75%
```

Uso recomendado:

```text
Fotos de usuario
Fotos de organizaciones
```

---

## Banner

```text
Dimensiones máximas: 1200x400
Calidad JPEG: 80%
```

Uso recomendado:

```text
Portadas de usuarios
Portadas de organizaciones
```

---

# Restricciones

## Tamaño máximo

```text
2 MB
```

## Formatos permitidos

```text
JPG
JPEG
PNG
WEBP
```

---

# Imagen de Perfil

El sistema no utiliza una imagen predeterminada.

Cuando un usuario no posee foto:

* El campo permanece en NULL.
* La interfaz muestra un avatar generado dinámicamente con la inicial del nombre.

Ejemplo:

```text
[A]
```

---

# Banner Predeterminado

Cuando un usuario u organización no posee banner configurado:

```text
/img/defaults/banner-default.png
```

es utilizado como imagen de portada.

Esto permite:

* Mantener una interfaz consistente.
* Evitar espacios vacíos.
* Informar visualmente que la portada puede personalizarse.

---

# Convención de Nombres

## Perfil

```text
img-perfil-{idUsuario}.jpg
```

Ejemplo:

```text
img-perfil-15.jpg
```

---

## Banner

```text
banner-perfil-{idUsuario}.jpg
```

Ejemplo:

```text
banner-perfil-15.jpg
```

---

# Comportamiento de Actualización

Cuando una imagen es reemplazada:

1. Se valida el archivo recibido.
2. Se procesa y optimiza la imagen.
3. Se sobrescribe el archivo existente.
4. Se actualiza la ruta almacenada.

Esto evita la acumulación de imágenes obsoletas.

---

# Beneficios

* Menor consumo de almacenamiento.
* Imágenes optimizadas para web.
* Nombres de archivos predecibles.
* Arquitectura centralizada.
* Fácil extensión para eventos y publicidades.
* Compatible con despliegues en Windows y Linux.

---

# Próximas Extensiones

La infraestructura fue diseñada para admitir nuevos tipos de imágenes:

```csharp
public enum TipoImagen
{
    Perfil,
    Banner,
    Evento,
    Publicidad
}
```

Cada tipo podrá definir:

* Dimensiones.
* Calidad.
* Carpeta de almacenamiento.

sin modificar la lógica principal del sistema.
