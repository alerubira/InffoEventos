# Notificaciones a suscriptores en tiempo real

## Descripción

Cuando un organizador crea una notificación para un evento publicado, InffoEventos la distribuye a los suscriptores del evento por dos canales:

1. Correo electrónico a cada suscriptor vinculado al evento.
2. Actualización en tiempo real de la página pública mediante SignalR.

El envío se ejecuta únicamente al crear una notificación. Las operaciones de edición y eliminación no envían nuevos correos.

## Flujo de creación y distribución

1. El organizador crea la notificación desde `NotificacionController`.
2. `NotificacionService` verifica que el evento exista, esté publicado y pertenezca al organizador autenticado.
3. La notificación se guarda mediante `INotificacionRepository`.
4. `EnviarNotificacionSuscriptoresService` obtiene los emails desde `SuscriptorEvento`.
5. El servicio envía el correo a cada suscriptor.
6. El servicio publica la novedad en el grupo SignalR del evento.
7. La campana de la vista pública recibe el mensaje y actualiza su contador y listado sin recargar la página.

## Resultado de las operaciones

Los servicios utilizan `ResultadoOperacion`, siguiendo el patrón de la aplicación.

- Si la notificación no se guarda, `NotificacionService` devuelve un resultado fallido.
- Si se guarda correctamente y se distribuye, devuelve éxito con el mensaje: `Notificación creada y enviada a los suscriptores.`
- Si ya se guardó pero falla el envío de correo o SignalR, la notificación se conserva y se devuelve éxito con una advertencia de distribución. Esto evita informar que la creación falló cuando el registro ya existe en la base de datos.

`EnviarNotificacionSuscriptoresService` atrapa las excepciones de distribución y devuelve `ResultadoOperacion.Fail(...)`; el servicio de notificaciones traduce ese resultado en el mensaje mostrado al organizador.

## Envío por correo

El repositorio `SuscripcionEventoRepository` implementa:

```csharp
Task<List<string>> ObtenerEmailsPorEventoAsync(int idEvento);
```

La consulta recupera los emails únicos de los suscriptores vinculados al evento. Para cada uno, `IEmailService` envía un correo con:

- El título del evento.
- El mensaje creado por el organizador.
- La fecha y hora de creación de la notificación.

El título y el mensaje se codifican para HTML antes de incorporarse al cuerpo del correo.

## Actualización en tiempo real

### Hub

`NotificacionHub` está disponible en:

```text
/hubs/notificaciones
```

Al conectarse, la página pública envía `idEvento` como parámetro. El hub incorpora esa conexión al grupo `evento-{idEvento}`.

Al crear una notificación, el servicio emite el método cliente:

```text
RecibirNotificacion
```

El mensaje contiene `Mensaje` y `Fecha` mediante `NotificacionTiempoRealDTO`.

### Vista pública

`Views/Evento/Ver.cshtml` carga el cliente de SignalR y se conecta automáticamente al hub para el evento actual.

`Views/Shared/EventoPublico/_NotificacionesEvento.cshtml` muestra la campana incluso cuando todavía no hay avisos. Cuando recibe `RecibirNotificacion`:

- Elimina el estado vacío, si corresponde.
- Inserta la nueva notificación al inicio de la lista.
- Actualiza y muestra el contador de la campana.
- Formatea la fecha en español de Argentina.

Si el navegador no puede conectar con SignalR, las notificaciones ya cargadas continúan disponibles; solo se pierde la actualización sin recarga.

## Componentes

| Tipo | Componente | Responsabilidad |
| --- | --- | --- |
| Servicio | `NotificacionService` | Guarda la notificación, aplica autorizaciones y coordina la distribución. |
| Servicio | `EnviarNotificacionSuscriptoresService` | Envía correos y emite la actualización por SignalR. |
| Repositorio | `SuscripcionEventoRepository` | Obtiene los correos de los suscriptores del evento. |
| Hub | `NotificacionHub` | Agrupa conexiones de la página pública por evento. |
| DTO | `NotificacionTiempoRealDTO` | Transporta mensaje y fecha al cliente. |
| Vista | `Ver.cshtml` | Conecta el cliente SignalR y actualiza el DOM. |
| Parcial | `_NotificacionesEvento.cshtml` | Renderiza la campana y el listado de avisos. |
| Configuración | `Program.cs` | Registra SignalR y expone el endpoint del hub. |
