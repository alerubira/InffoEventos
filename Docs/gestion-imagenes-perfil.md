# Gestión de Imágenes de Perfil

## Objetivo

Incorporar la carga y actualización de imágenes de perfil de usuario dentro de InffoEventos, permitiendo que cada usuario gestione su propio logo o imagen representativa de forma segura y optimizada.

---

# Componentes Incorporados

## ImagenHelper

Se implementó la clase estática `ImagenHelper` para centralizar la gestión de imágenes.

### Funcionalidades

* Validación de formatos permitidos.
* Validación de tamaño máximo.
* Redimensionamiento automático.
* Conversión a formato JPG.
* Compresión de imágenes.
* Guardado en directorios específicos.
* Actualización de imágenes existentes.
* Eliminación de imágenes antiguas cuando corresponda.

---

## Rutas de almacenamiento

Se incorporó la clase:

```csharp
public static class Rutas
{
    public const string UPLOADS = "uploads";
    public const string EVENTOS = "uploads/eventos";
    public const string PERFILES = "uploads/perfiles";
    public const string BANNERS = "uploads/banners";

    public const string IMG_BANNER_DEFAULT =
        "/img/defaults/banner-default.png";
}
```

### Estructura

```text
wwwroot
│
├── img
│   └── defaults
│       └── banner-default.png
│
└── uploads
    ├── perfiles
    ├── banners
    └── eventos
```

---

# Actualización de Logo

## Servicio

Se agregó la operación:

```csharp
Task<ResultadoOperacion> ActualizarLogo(
    IFormFile logo,
    int idUsuario,
    int idClaim);
```

### Validaciones

* El usuario debe existir.
* El usuario autenticado debe coincidir con el usuario editado.
* La imagen debe cumplir las validaciones definidas en `ImagenHelper`.

---

# Interfaz de Usuario

La vista `Usuario/Detalle` ahora permite:

* Visualizar imagen de perfil.
* Mostrar inicial del usuario cuando no existe imagen.
* Actualizar imagen mediante formulario oculto.
* Mantener una experiencia responsive.

---

# Formulario de Carga

Se incorporó un formulario oculto para la actualización del logo.

Características:

* Selector de archivos.
* Botón Guardar.
* Botón Cancelar.
* Soporte para JPG, PNG y WEBP.

---

# JavaScript Reutilizable

Archivo:

```text
wwwroot/js/mostrarFormulario.js
```

Funciones:

```javascript
mostrarFormulario(idFormulario)
ocultarFormulario(idFormulario)
```

Objetivos:

* Mostrar formularios ocultos.
* Ocultar formularios sin recargar la página.
* Limpiar el selector de archivos al cancelar.

Este archivo queda disponible para futuras funcionalidades:

* Banner de organización.
* Imagen de evento.
* Imagen de publicidad.
* Galerías.

---

# Nomenclatura de Archivos

Se adoptó una estrategia de nombres estables.

Ejemplos:

```text
logo-1.jpg
logo-25.jpg
logo-100.jpg
```

Ventajas:

* No se generan archivos duplicados.
* Las actualizaciones sobrescriben la imagen existente.
* Se simplifica la administración de almacenamiento.

---

# Seguridad

La autorización se realiza comparando:

```text
idUsuario
```

contra:

```text
ClaimTypes.NameIdentifier
```

De esta forma un usuario sólo puede modificar sus propias imágenes.

---

# Próximas Mejoras

## Banner de Organización

Implementar:

```csharp
ActualizarBanner(...)
```

utilizando la misma infraestructura de imágenes.

---

## Imágenes de Eventos

Implementar:

```csharp
ActualizarImagenEvento(...)
```

almacenando los archivos dentro de:

```text
uploads/eventos
```

---

## Publicidades

Implementar:

```csharp
ActualizarImagenPublicidad(...)
```

permitiendo reutilizar completamente el flujo actual.

---

# Estado Actual

Implementado y funcional:

* Carga de logo.
* Actualización de logo.
* Validación de imágenes.
* Redimensionamiento automático.
* Compresión JPG.
* Vista responsive.
* Formulario dinámico.
* Script reutilizable.

Pendiente:

* Banner.
* Eventos.
* Publicidades.
* Vista previa antes de guardar.
* Carga asíncrona mediante AJAX.
