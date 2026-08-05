# Vista Previa y Edicion de Eventos

## Descripción

Se incorpora una vista previa de eventos para que los organizadores puedan visualizar cómo se mostrará un evento antes de ser publicado.

La vista previa utiliza información real del evento y simula la experiencia final del usuario.

---

## Objetivo

Permitir validar:

* Diseño visual.
* Información cargada.
* Organización del contenido.
* Datos de contacto.
* Ubicación.
* Auspiciantes.

Antes de publicar un evento.

---

## Acceso

La vista previa puede ser accedida desde:

### Creación de Evento

```text
Crear Evento
    ↓
Guardar Borrador
    ↓
Vista Previa
```

### Listado de Eventos del Organizador

```text
Mis Eventos
    ↓
Vista Previa
```

Ambos flujos utilizan una única acción de controlador.

---

## Información Mostrada

### Cabecera

* Título del evento.
* Fecha.
* Hora.
* Tipo de evento.
* Precio.

---

### Banner Principal

Se muestra:

* Imagen principal del evento.

En ausencia de imagen:

```text
wwwroot/img/defaults/banner-default.png
```

---

### Descripción

Información general del evento.

---

### Ubicación

Se visualizan:

* Nombre del lugar.
* Dirección.
* Ciudad.
* Provincia.
* País.

---

### Entradas

Se muestran:

* Precio.
* Lugar de venta.

Cuando corresponda.

---

### Reglas de Ingreso

Información opcional definida por el organizador.

---

### Accesibilidad

Información opcional para asistentes.

---

### Organizador

Se muestran:

* Banner de organización.
* Logo.
* Nombre de organización.
* Correo electrónico.
* Teléfono.

Cuando no existan imágenes asociadas se utiliza:

```text
wwwroot/img/defaults/banner-default.png
```

---

### Auspiciantes

Los auspiciantes asociados al evento se muestran mediante un carrusel.

Cada elemento puede incluir:

* Imagen.
* Nombre.
* Información complementaria.

---

## Botones Disponibles

### Publicar Evento

Preparado para futura implementación.

Permitirá cambiar el estado del evento de borrador a publicado.

---

## Enlace Público

La vista previa muestra la URL pública que tendrá el evento.

Comportamiento según el estado del evento:

- **Borrador:** se informa que el enlace estará disponible al publicarlo.
- **Pendiente de publicación:** se mantiene visible la URL, pero aún no puede compartirse.
- **Publicado:** se habilita un botón para copiar el enlace al portapapeles.

El enlace utiliza el slug único del evento.

Ejemplo:

```text
https://misitio.com/Evento/Ver/festival-rock
```

La copia se realiza utilizando la API Clipboard del navegador, con un mecanismo alternativo para navegadores que no la soporten.

---

## Obtención de Datos

La vista previa utiliza la obtención completa del evento incluyendo:

```text
Evento
├── Usuario
├── TipoEvento
├── Ubicacion
└── Auspiciantes
```

---

## Estado Actual

Implementado:

* Vista previa funcional.
* Información completa del evento.
* Organizador.
* Ubicación.
* Auspiciantes.
* Imágenes predeterminadas.
* URL pública mediante slug.
* Copia del enlace público al portapapeles.

Pendiente:

* Compartir el evento en redes sociales.
* Mapa interactivo.
---

# Edición Dinámica del Preview

Además de visualizar el evento, la vista previa permite editar diferentes secciones sin abandonar la página.

Cada formulario funciona de manera independiente y actualiza únicamente la información correspondiente mediante peticiones AJAX utilizando **Fetch API**.

---

## Formularios disponibles

Actualmente es posible editar las siguientes secciones:

- Datos generales
- Descripción
- Reglas de ingreso
- Accesibilidad
- Información de entradas
- Información de contacto

Cada formulario posee su propio ViewModel y validaciones independientes.

---

## Arquitectura

La actualización de la información mantiene la arquitectura por capas utilizada por el proyecto.

```text
Vista (Razor)

↓

JavaScript (Fetch API)

↓

EventoController

↓

EventoService

↓

EventoRepository

↓

Entity Framework Core

↓

Base de Datos
```

---

## Flujo de actualización

Cuando el usuario guarda un formulario se ejecuta el siguiente flujo:

```text
Usuario

↓

Completa un formulario

↓

Submit

↓

preventDefault()

↓

Fetch API

↓

EventoController

↓

EventoService

↓

EventoRepository

↓

SaveChanges()

↓

Respuesta JSON

↓

Actualización del Preview
```

La página no se recarga durante el proceso.

---

## ViewModels

Para desacoplar la información del modelo principal se incorporaron ViewModels específicos para cada sección.

- DatosGeneralesEventoVM
- DescripcionEventoVM
- ReglasIngresoVM
- AccesibilidadVM
- InformacionEntradasVM
- ContactoEventoVM

Esto permite validar únicamente los campos correspondientes a cada formulario.

---

## DTOs

Luego de cada actualización el servidor devuelve únicamente la información necesaria mediante DTOs específicos.

Ejemplos:

- DatosGeneralesActualizadosDTO
- DescripcionActualizadaDTO
- ReglasIngresoActualizadaDTO
- AccesibilidadActualizadaDTO
- InformacionEntradasActualizadaDTO
- ContactoEventoActualizadoDTO

De esta manera no es necesario devolver el objeto `Evento` completo.

---

## Validaciones

Antes de guardar una modificación se verifican, entre otras condiciones:

- Existencia del evento.
- Propiedad del evento por parte del usuario autenticado.
- Estado del evento.
- Fecha válida.
- Precio válido.
- Existencia del tipo de evento.
- Generación automática de un nuevo Slug cuando cambia el título.

Las validaciones se realizan en la capa de servicios antes de persistir los cambios.

---

## Scripts incorporados

| Archivo | Responsabilidad |
|----------|-----------------|
| toggleFormulario.js | Mostrar y ocultar formularios |
| fechFormularios.js | Envío de formularios mediante Fetch API |
| preViewActualizar.js | Actualizar dinámicamente el contenido del Preview |
| ActualizarContadoresTxA.js | Actualizar contadores de caracteres |

---

## Beneficios

- No es necesario recargar la página.
- Mejor experiencia de usuario.
- Menor tráfico entre cliente y servidor.
- Código modular.
- Fácil incorporación de nuevos formularios editables.
- Separación entre lógica de negocio y presentación.
