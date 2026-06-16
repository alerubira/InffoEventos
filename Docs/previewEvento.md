# Vista Previa de Eventos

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

### Copiar Enlace

Actualmente deshabilitado.

Será habilitado cuando exista una URL pública del evento.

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

Pendiente:

* Publicación de eventos.
* URL pública por slug.
* Copiar enlace.
* Compartir en redes sociales.
* Mapa interactivo.
