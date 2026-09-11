# Inscripción de suscriptores a eventos

## Descripción

La vista pública de cada evento permite que cualquier visitante se inscriba para recibir novedades. La inscripción se realiza con una dirección de email y requiere comprobar que el visitante tiene acceso a esa casilla mediante un código numérico de seis dígitos.

La funcionalidad reutiliza los registros existentes de `Suscriptor` y `SuscriptorEvento`:

- Si el email ya pertenece a un suscriptor, se reutiliza ese registro.
- Si el email no existe, se crea un suscriptor nuevo.
- En ambos casos, se crea el vínculo con el evento únicamente si todavía no existe.

## Acceso desde la vista pública

En `Views/Shared/EventoPublico/_AccionesEvento.cshtml` se muestra el botón **Inscribirme**. El enlace dirige a `SuscripcionEventoController.Crear` y envía el identificador y el *slug* del evento.

Solo pueden iniciarse inscripciones para eventos que cumplan todas estas condiciones:

1. Existen.
2. Están en estado `Publicado`.
3. Están dentro del período de publicación configurado.

Si una condición deja de cumplirse, el visitante es redirigido a la página pública con un mensaje de error, en lugar de recibir una página 404.

## Flujo de inscripción

1. El visitante ingresa su email en `Views/SuscripcionEvento/Crear.cshtml`.
2. `SuscripcionEventoService` valida la disponibilidad pública del evento.
3. `IEmailVerificationService` genera y envía un código numérico de seis dígitos, válido por diez minutos.
4. La solicitud pendiente (email, evento y *slug*) se guarda temporalmente en sesión.
5. El visitante ingresa el código en `Views/SuscripcionEvento/ConfirmarCodigo.cshtml`.
6. El código se valida y se marca como usado.
7. El suscriptor se crea o recupera, se vincula al evento y se registra la suscripción Web Push.
8. La sesión pendiente se elimina y el visitante vuelve a la página pública con un mensaje de éxito.

La pantalla de confirmación permite reenviar el código mientras la sesión siga vigente.

## Persistencia y transacción

`SuscripcionEventoRepository.VincularSuscriptorAsync` ejecuta el proceso de persistencia dentro de una transacción de base de datos:

1. Busca un suscriptor por email normalizado (sin espacios y en minúsculas).
2. Si no existe, lo agrega al contexto.
3. Comprueba si ya existe el vínculo entre el suscriptor y el evento.
4. Si falta, agrega un `SuscriptorEvento`.
5. Guarda los cambios y confirma la transacción.

Si cualquier paso falla, se ejecuta `RollbackAsync`. De este modo no puede persistirse un suscriptor nuevo sin su vínculo al evento por un fallo intermedio.

El servicio captura los errores de persistencia y devuelve un resultado fallido para que el controlador muestre un mensaje claro al visitante.

## Componentes

| Capa | Componente | Responsabilidad |
| --- | --- | --- |
| Controlador | `SuscripcionEventoController` | Gestiona formularios, sesión, redirecciones y mensajes de resultado. |
| Servicio | `SuscripcionEventoService` | Valida que el evento sea público, solicita o valida el código y coordina la suscripción. |
| Repositorio | `SuscripcionEventoRepository` | Crea o recupera el suscriptor y lo vincula al evento dentro de una transacción. |
| Verificación | `IEmailVerificationService` | Genera, envía y valida el código de email. |
| Vistas | `Crear.cshtml` y `ConfirmarCodigo.cshtml` | Solicitan el email y el código de confirmación. |
| Modelos de vista | `SuscripcionEventoVM` y `ConfirmarSuscripcionVM` | Transportan los datos y aplican validaciones de formulario. |

## Mensajes al visitante

- Tras una inscripción correcta: **"Te inscribiste al evento correctamente."**
- Si no se puede persistir la inscripción: **"No se pudo completar la inscripción. Intentá nuevamente."**
- Si el evento dejó de estar disponible: **"El evento ya no está disponible para inscripciones."**
- Si la sesión vence: se solicita iniciar nuevamente el proceso.
## Suscripción a notificaciones Web Push

La inscripción a un evento requiere que el visitante permita recibir notificaciones del navegador. La suscripción Web Push es obligatoria para completar la inscripción.

El objetivo es permitir que InffoEventos pueda enviar notificaciones al suscriptor incluso cuando la página del evento no esté abierta.

### Flujo de suscripción Push

La suscripción Web Push se realiza desde `Views/SuscripcionEvento/Crear.cshtml` mediante JavaScript:

1. Se registra el Service Worker `/service-worker.js`.

2. Al enviar el formulario, se verifica el estado del permiso de notificaciones del navegador.

3. Si el permiso ya fue concedido, se crea o recupera la suscripción Push.

4. Si el permiso todavía no fue solicitado, se solicita al navegador.

5. Si el visitante concede el permiso, se crea la suscripción mediante `PushManager`.

6. Se obtienen los datos necesarios de la suscripción:

   * `endpoint`
   * `p256dh`
   * `auth`

7. Estos valores se almacenan temporalmente en campos ocultos del formulario.

8. El formulario continúa con el flujo normal de verificación mediante email.

9. Una vez validado el código, `SuscripcionEventoRepository.VincularSuscriptorAsync` guarda la suscripción Push asociándola al suscriptor.

Si el visitante rechaza el permiso, las notificaciones están bloqueadas o el navegador no permite Web Push, la inscripción no se completa.

### Persistencia de la suscripción Push

Las suscripciones de navegador se almacenan en la tabla `suscripcion_push`.

El modelo `SuscripcionPush` contiene:

| Campo               | Descripción                                                         |
| ------------------- | ------------------------------------------------------------------- |
| `idSuscripcionPush` | Identificador de la suscripción Push.                               |
| `idSuscriptor`      | Suscriptor al que pertenece la suscripción.                         |
| `endpoint`          | Endpoint proporcionado por el navegador para enviar notificaciones. |
| `p256dh`            | Clave pública utilizada para cifrar la notificación.                |
| `auth`              | Secreto de autenticación de la suscripción.                         |

Un mismo `Suscriptor` puede tener varias suscripciones Push. Esto permite que una misma persona reciba notificaciones desde distintos navegadores o dispositivos.

El `endpoint` no identifica por sí solo a un suscriptor. Un mismo navegador o dispositivo puede ser utilizado por distintas personas, por lo que no se establece una restricción de unicidad global sobre este campo.

Para evitar duplicados, el repositorio comprueba si ya existe una suscripción con la combinación:

`idSuscriptor + endpoint`

Si esa suscripción ya existe, no se crea un nuevo registro.

### Relación entre suscripción al evento y suscripción Push

`SuscriptorEvento` continúa representando exclusivamente la relación entre un suscriptor y un evento.

`SuscripcionPush` representa los dispositivos o navegadores mediante los cuales ese suscriptor puede recibir notificaciones.

La relación conceptual es:

`Suscriptor → SuscriptorEvento → Evento`

y, de forma independiente:

`Suscriptor → SuscripcionPush`

Por lo tanto, eliminar una suscripción a un evento no elimina las suscripciones Push del suscriptor. Estas pueden seguir siendo utilizadas para otros eventos a los que el mismo suscriptor esté vinculado.

### Service Worker

El Service Worker se encuentra en:

`wwwroot/service-worker.js`

Se registra desde el cliente mediante:

`navigator.serviceWorker.register('/service-worker.js')`

Su alcance es `/`, permitiendo que posteriormente pueda recibir y mostrar notificaciones Push aunque la página del evento no se encuentre abierta.

### Configuración VAPID

Web Push utiliza claves VAPID para identificar la aplicación que envía las notificaciones.

Las claves se configuran mediante la sección `Vapid` de la configuración de la aplicación:

```json
"Vapid": {
    "Subject": "...",
    "PublicKey": "...",
    "PrivateKey": "..."
}
```

La clave pública se expone al navegador para permitir la creación de la suscripción Push.

La clave privada permanece exclusivamente en el servidor y será utilizada posteriormente para realizar el envío de las notificaciones.

### Componentes adicionales

| Tipo           | Componente                     | Responsabilidad                                                                    |
| -------------- | ------------------------------ | ---------------------------------------------------------------------------------- |
| Modelo         | `SuscripcionPush`              | Representa una suscripción Web Push.                                               |
| Modelo         | `Suscriptor`                   | Mantiene las suscripciones Push asociadas al suscriptor.                           |
| Vista          | `Crear.cshtml`                 | Solicita el permiso y transporta los datos Push al servidor.                       |
| JavaScript     | `push-notifications.js`        | Registra el Service Worker, solicita permisos y crea la suscripción Push.          |
| Service Worker | `service-worker.js`            | Punto de entrada para futuras notificaciones recibidas en segundo plano.           |
| Repositorio    | `SuscripcionEventoRepository`  | Persiste la suscripción Push y evita duplicados por suscriptor y endpoint.         |
| Configuración  | `appsettings.Development.json` | Contiene la configuración VAPID utilizada durante el desarrollo.                   |
| Paquete        | `WebPush`                      | Proporciona la infraestructura necesaria para el envío Web Push desde el servidor. |

### Estado actual

La inscripción Web Push se encuentra implementada y probada en Chrome.

Actualmente el sistema puede:

* Solicitar el permiso de notificaciones.
* Detectar si el permiso ya fue concedido o rechazado.
* Registrar el Service Worker.
* Crear una `PushSubscription`.
* Obtener `endpoint`, `p256dh` y `auth`.
* Asociar la suscripción Push con el suscriptor.
* Evitar duplicar la misma suscripción para un mismo suscriptor.
* Persistir la información en `suscripcion_push`.

El envío efectivo de notificaciones Web Push y su recepción mediante el Service Worker corresponden a una etapa posterior.
