# Notificaciones a suscriptores en tiempo real

## Descripción

Cuando un organizador crea una notificación para un evento publicado, InffoEventos la distribuye a los suscriptores del evento mediante tres canales:

1. Correo electrónico a cada suscriptor vinculado al evento.
2. Actualización en tiempo real de la página pública mediante SignalR.
3. Notificación Web Push al navegador o dispositivo del suscriptor.

La distribución se realiza automáticamente según la situación de la notificación:

* **Nueva:** se genera cuando el organizador crea una notificación.
* **Corrección:** se genera cuando el organizador modifica una notificación que ya había sido enviada.
* **Eliminar:** se genera cuando el organizador elimina una notificación que ya había sido enviada. Se utiliza el mensaje original para identificar qué notificación fue eliminada.

Las notificaciones nuevas y las correcciones se conservan en la página pública. Una notificación eliminada deja de estar disponible en la base de datos, pero se informa de su eliminación a los suscriptores mediante los canales de distribución.

---

## Situaciones de una notificación

El comportamiento del envío se determina mediante el enum `SituacionNotificacion`.

```csharp
public enum SituacionNotificacion
{
    Nueva,
    Correccion,
    Eliminar
}
```

El servicio `EnviarNotificacionSuscriptoresService` recibe esta situación para determinar el título que se utilizará en los diferentes canales de distribución.

### Nueva

Se utiliza al crear una notificación.

Ejemplo:

```text
Nueva notificación: Reggae Tili
```

### Corrección

Se utiliza al editar una notificación que ya había sido enviada.

Ejemplo:

```text
Corrección: Reggae Tili
```

El mensaje corresponde al contenido actualizado por el organizador.

La corrección se distribuye automáticamente, sin solicitar una confirmación adicional.

### Eliminar

Se utiliza al eliminar una notificación que ya había sido enviada.

Ejemplo:

```text
Notificación eliminada: Reggae Tili
```

En este caso se conserva en memoria la información de la notificación antes de eliminarla de la base de datos, de manera que el mensaje original pueda enviarse como referencia.

Por ejemplo:

```text
Nueva notificación: Reggae Tili
El evento comienza a las 20:00.

Notificación eliminada: Reggae Tili
El evento comienza a las 20:00.
```

De esta manera, el suscriptor puede identificar exactamente qué comunicación fue eliminada.

---

## Flujo de creación y distribución

1. El organizador crea la notificación desde `NotificacionController`.
2. `NotificacionService` verifica que el evento exista, esté publicado y pertenezca al organizador autenticado.
3. La notificación se guarda mediante `INotificacionRepository`.
4. `EnviarNotificacionSuscriptoresService` obtiene los suscriptores vinculados al evento.
5. El servicio envía el correo electrónico a cada suscriptor.
6. El servicio publica la novedad en el grupo SignalR correspondiente al evento.
7. El servicio envía la notificación mediante Web Push a los navegadores suscriptos.
8. La página pública actualiza el listado de notificaciones sin necesidad de recargar.

En una corrección, se repite el proceso utilizando `SituacionNotificacion.Correccion`.

En una eliminación, primero se obtiene la notificación, luego se elimina de la base de datos y finalmente se utiliza la información obtenida para distribuir el aviso de eliminación.

---

## Envío por correo

El repositorio `SuscripcionEventoRepository` implementa:

```csharp
Task<List<string>> ObtenerEmailsPorEventoAsync(int idEvento);
```

La consulta recupera los emails únicos de los suscriptores vinculados al evento.

Para cada suscriptor, `IEmailService` envía un correo con:

* El título correspondiente a la situación de la notificación.
* El mensaje de la notificación.
* La fecha y hora de creación de la notificación.

El título puede corresponder a:

* `Nueva notificación: {evento.titulo}`
* `Corrección: {evento.titulo}`
* `Notificación eliminada: {evento.titulo}`

El título y el mensaje se codifican para HTML antes de incorporarse al cuerpo del correo.

---

## Actualización en tiempo real mediante SignalR

### Hub

`NotificacionHub` está disponible en:

```text
/hubs/notificaciones
```

Al conectarse, la página pública envía `idEvento` como parámetro.

El hub incorpora esa conexión al grupo:

```text
evento-{idEvento}
```

Al distribuir una notificación, el servicio emite el método cliente:

```text
RecibirNotificacion
```

El mensaje contiene la información necesaria para mostrar la notificación mediante `NotificacionTiempoRealDTO`.

El DTO se encuentra en:

```text
DTOs/Notificaciones/NotificacionTiempoRealDTO.cs
```

### Vista pública

`Views/Evento/Ver.cshtml` carga el cliente de SignalR y establece la conexión con el hub para el evento actual.

`Views/Shared/EventoPublico/_NotificacionesEvento.cshtml` muestra la campana y el listado de notificaciones.

Cuando recibe `RecibirNotificacion`:

* Elimina el estado vacío, si corresponde.
* Crea el elemento de la nueva notificación.
* Muestra el título si existe.
* Muestra el mensaje.
* Muestra la fecha.
* Inserta la notificación al inicio de la lista.
* Actualiza el contador de la campana.

Esto permite que una nueva notificación, una corrección o un aviso de eliminación aparezcan inmediatamente para los visitantes que tienen abierta la página del evento.

Si el navegador no puede conectar con SignalR, las notificaciones ya cargadas continúan disponibles; solamente se pierde la actualización en tiempo real.

---

## Web Push

Web Push permite enviar una notificación al navegador o dispositivo del suscriptor aunque este no tenga abierta la página pública del evento.

La suscripción Web Push se realiza desde la vista pública del evento y está asociada a la suscripción del visitante al evento.

El email funciona como canal complementario de comunicación.

### Suscripción

El navegador solicita permiso al usuario para mostrar notificaciones.

Cuando el usuario acepta:

1. Se registra el Service Worker.
2. Se obtiene la suscripción Web Push utilizando la clave pública VAPID.
3. Se obtienen los datos de la suscripción:

   * `Endpoint`
   * `P256DH`
   * `Auth`
4. Estos datos se envían al servidor.
5. La suscripción queda asociada al evento.

La información de Web Push se almacena para permitir posteriores envíos a los suscriptores.

### Servicio de Web Push

La implementación se encuentra en:

```text
Services/WebPushService.cs
```

Su interfaz es:

```text
Services/Interfaces/IWebPushService.cs
```

El servicio obtiene las suscripciones Web Push correspondientes al evento y utiliza `WebPushClient` para realizar el envío.

Las claves VAPID se obtienen desde la configuración de la aplicación:

```text
Vapid:Subject
Vapid:PublicKey
Vapid:PrivateKey
```

El `Subject` debe utilizar un formato válido, por ejemplo:

```text
mailto:correo@dominio.com
```

### DTO de Web Push

El contenido enviado al navegador se representa mediante:

```text
DTOs/Notificaciones/NotificacionWebPushDTO.cs
```

El payload contiene:

* `Titulo`
* `Mensaje`
* `Fecha`
* `Imagen`
* `Url`

El título depende de `SituacionNotificacion`.

La imagen utiliza la imagen principal del evento.

La URL permite que el usuario pueda abrir directamente la página pública del evento al seleccionar la notificación.

### Service Worker

El Service Worker se encuentra en:

```text
wwwroot/service-worker.js
```

Su responsabilidad es:

* Recibir el evento `push`.
* Interpretar el payload recibido.
* Mostrar la notificación del sistema.
* Utilizar la imagen del evento.
* Asociar la URL del evento a la notificación.
* Abrir la página pública del evento cuando el usuario selecciona la notificación.

La notificación utiliza la propiedad `image` para mostrar el banner del evento como imagen principal.

El navegador y el sistema operativo determinan la presentación final de la imagen.

### Actualización del Service Worker

El Service Worker utiliza:

```javascript
self.skipWaiting();
```

durante la instalación y:

```javascript
clients.claim();
```

durante la activación.

La página también solicita una actualización del Service Worker mediante:

```javascript
registration.update();
```

Esto permite que las modificaciones realizadas al Service Worker sean detectadas y aplicadas sin tener que mantener indefinidamente una versión anterior en el navegador.

---

## Acción al seleccionar una notificación Web Push

Cada notificación Web Push incluye la URL pública del evento.

Cuando el usuario selecciona la notificación, el Service Worker ejecuta el evento `notificationclick` y abre la URL asociada.

De esta manera, una notificación como:

```text
Corrección: Reggae Tili

El horario correcto es a las 21:00.
```

permite acceder directamente a:

```text
/Eventos/reggae-tili
```

---

## Resultado de las operaciones

Los servicios utilizan `ResultadoOperacion`, siguiendo el patrón general de la aplicación.

Si la notificación no se guarda, `NotificacionService` devuelve un resultado fallido.

Si la notificación se guarda correctamente y la distribución se completa, se devuelve un resultado exitoso.

Si la notificación ya fue guardada pero falla alguno de los mecanismos de distribución, la notificación se conserva en la base de datos y se devuelve un resultado exitoso con una advertencia.

Esto evita informar que la creación, edición o eliminación falló cuando la operación principal sobre la base de datos ya fue realizada.

`EnviarNotificacionSuscriptoresService` controla los errores producidos durante la distribución y devuelve `ResultadoOperacion`.

---

## Componentes

| Tipo           | Componente                              | Responsabilidad                                                                               |
| -------------- | --------------------------------------- | --------------------------------------------------------------------------------------------- |
| Servicio       | `NotificacionService`                   | Guarda, modifica y elimina notificaciones, aplica autorizaciones y coordina la distribución.  |
| Servicio       | `EnviarNotificacionSuscriptoresService` | Coordina el envío por correo, SignalR y Web Push.                                             |
| Servicio       | `WebPushService`                        | Realiza el envío de notificaciones Web Push.                                                  |
| Repositorio    | `SuscripcionEventoRepository`           | Obtiene los emails y las suscripciones Web Push de los eventos.                               |
| Hub            | `NotificacionHub`                       | Agrupa las conexiones de las páginas públicas por evento.                                     |
| Enum           | `SituacionNotificacion`                 | Determina si el envío corresponde a una nueva notificación, una corrección o una eliminación. |
| DTO            | `NotificacionTiempoRealDTO`             | Transporta la información de la notificación al cliente mediante SignalR.                     |
| DTO            | `NotificacionWebPushDTO`                | Define el contenido enviado mediante Web Push.                                                |
| Vista          | `Ver.cshtml`                            | Conecta el cliente SignalR y participa en la suscripción Web Push.                            |
| Parcial        | `_NotificacionesEvento.cshtml`          | Renderiza la campana y el listado de notificaciones.                                          |
| JavaScript     | `push-notifications.js`                 | Gestiona el registro del Service Worker y la suscripción Web Push.                            |
| Service Worker | `service-worker.js`                     | Recibe y muestra las notificaciones Web Push y gestiona el clic sobre ellas.                  |
| Configuración  | `Program.cs`                            | Registra SignalR y los servicios necesarios para Web Push.                                    |
| Configuración  | `appsettings.json`                      | Contiene la configuración de VAPID para Web Push.                                             |
