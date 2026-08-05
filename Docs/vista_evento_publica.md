# Vista Pública de Eventos

## Descripción

Se incorpora la vista pública de eventos, accesible mediante un **slug único**, donde cualquier visitante puede visualizar toda la información publicada por el organizador sin necesidad de iniciar sesión.

La vista utiliza un `EventoPublicoVM`, evitando exponer directamente la entidad `Evento` y mostrando únicamente la información destinada al público.

---

## Objetivo

Permitir que los asistentes puedan consultar toda la información relevante del evento mediante una URL pública y amigable.

---

## Acceso

La vista pública se accede mediante un slug único.

Ejemplo:

```
/Evento/Ver/concierto-rock-san-luis
```

Cada evento publicado posee una URL permanente generada automáticamente a partir del título.

---

## Información mostrada

La página pública muestra:

- Banner del evento.
- Título.
- Fecha.
- Hora.
- Tipo de evento.
- Precio de la entrada.
- Descripción.
- Ubicación.
- Información de entradas.
- Reglas de ingreso.
- Accesibilidad.
- Auspiciantes.
- Información de contacto.

---

## Banner

Se muestra:

- Imagen principal del evento.
- Imagen por defecto cuando el organizador no cargó un banner.

---

## Datos generales

Incluye:

- Título.
- Fecha.
- Hora.
- Tipo de evento.
- Precio.

Los valores no informados se muestran como:

- "No informado"

---

## Descripción

Se muestra respetando los saltos de línea ingresados por el organizador.

Si no existe descripción, la sección no se muestra.

---

## Ubicación

Incluye:

- Nombre del lugar.
- Dirección.
- Ciudad.
- Provincia.
- País.

Solo se muestra cuando el evento posee una ubicación asociada.

---

## Información de entradas

Incluye:

- Precio.
- Lugar de venta.
- Promociones.

Si no existe información adicional, únicamente se muestra el precio.

---

## Reglas de ingreso

Permite informar:

- Restricciones.
- Edad mínima.
- Objetos permitidos.
- Objetos prohibidos.
- Recomendaciones.

La sección solo aparece cuando existe información.

---

## Accesibilidad

Permite informar datos relacionados con:

- Accesos.
- Estacionamiento.
- Calles de ingreso.
- Calles cortadas.
- Espacios reservados.
- Servicios para personas con movilidad reducida.

La sección solo aparece cuando existe información.

---

## Auspiciantes

Los auspiciantes se muestran mediante un carrusel.

Características:

- Hasta cuatro auspiciantes visibles por página.
- Navegación mediante controles laterales.
- Imagen del auspiciante.
- Nombre.
- Descripción resumida.

Cuando el texto es demasiado largo:

- Se muestran únicamente tres líneas.
- Al hacer clic se abre un modal con la información completa.

Si el evento no posee auspiciantes, la sección no se muestra.

---

## Información de contacto

Incluye:

- Información de contacto.
- Redes sociales.
- Sitio web.

Solo se muestran los campos que contienen información.

---

## Arquitectura

Se incorpora un ViewModel específico para la vista pública.

```
EventoPublicoVM
```

Compuesto por:

- Datos generales.
- Ubicación.
- Lista de auspiciantes.

También se incorporan:

```
UbicacionPublicaVM
AuspiciantePublicoVM
```

De esta forma la vista pública queda desacoplada de las entidades del dominio.

---

## Servicio

Se incorpora un método encargado de obtener un evento publicado mediante su slug.

El servicio:

- Busca únicamente eventos publicados.
- Obtiene las relaciones necesarias.
- Mapea la entidad hacia `EventoPublicoVM`.
- Devuelve un resultado de operación.

---

## Repositorio

Se agrega un método para obtener un evento publicado por slug incluyendo:

- Tipo de evento.
- Ubicación.
- Auspiciantes.

La consulta utiliza `AsNoTracking()` para optimizar el rendimiento al tratarse de una vista únicamente de lectura.

---

## Slug

Cada evento posee un slug único generado automáticamente.

En caso de existir un slug repetido, se agrega un sufijo incremental.

Ejemplo:

```
festival-rock
festival-rock-1
festival-rock-2
```

Esto garantiza URLs únicas para todos los eventos publicados.

---

## Beneficios

- URLs amigables para compartir.
- Mejor posicionamiento SEO.
- Separación entre entidades y vistas públicas.
- Mayor seguridad al no exponer el modelo de dominio.
- Código desacoplado mediante ViewModels.
- Mejor experiencia de navegación para los asistentes.
- Escalabilidad para futuras funcionalidades públicas.