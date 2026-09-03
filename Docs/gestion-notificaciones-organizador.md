# Gestión de notificaciones del organizador

## Descripción

Esta funcionalidad permite a un usuario con rol de **Organizador** administrar las notificaciones internas de cada uno de sus eventos publicados. Una notificación contiene un mensaje de hasta 200 caracteres y la fecha en que fue creada.

Las notificaciones de este módulo son registros almacenados en la base de datos; esta funcionalidad no realiza envíos por correo electrónico. Además de administrarlas, el organizador puede publicarlas para que sean consultadas desde la vista pública de su evento.

## Acceso y reglas de autorización

El controlador `NotificacionController` está protegido por la política `Organizador`. Además, antes de ejecutar una operación el servicio comprueba que:

1. El evento exista.
2. El evento se encuentre en estado `Publicado`.
3. El evento pertenezca al usuario autenticado.

Por lo tanto, un organizador no puede consultar ni modificar notificaciones de eventos ajenos, ni administrar las de un evento que no esté publicado.

El acceso se ofrece desde **Mis Eventos** mediante el botón con el icono de campana de cada evento.

## Datos gestionados

La entidad `Notificacion` se persiste en la tabla `notificacion` y contiene los siguientes campos:

| Campo | Descripción |
| --- | --- |
| `idNotificacion` | Identificador interno de la notificación. |
| `idEvento` | Identificador del evento al que pertenece. |
| `mensaje` | Contenido de la notificación. Es obligatorio y admite hasta 200 caracteres. |
| `fecha` | Fecha y hora de creación. |

## Operaciones disponibles

### Consultar notificaciones

La acción `GET /Notificacion/Index?idEvento={idEvento}` muestra el nombre del evento y sus notificaciones, ordenadas de la más reciente a la más antigua. Cuando no existen registros, la vista informa que todavía no hay notificaciones para el evento.

### Crear una notificación

1. Desde el listado, seleccionar **Nueva notificación**.
2. Completar el campo **Mensaje**.
3. Confirmar con **Crear notificación**.

La acción `POST /Notificacion/Create` valida el formulario y la autorización. Si la operación es correcta, el servicio asigna `DateTime.Now` a `fecha`, guarda el registro y redirige al listado del evento.

### Editar una notificación

1. Desde el listado, seleccionar el botón de edición de la notificación.
2. Actualizar el mensaje.
3. Confirmar con **Guardar cambios**.

La acción `POST /Notificacion/Edit` mantiene la fecha original en modo de solo lectura. Antes de actualizar, se vuelve a validar que la notificación pertenezca a un evento autorizado.

### Eliminar una notificación

1. Abrir la edición de la notificación.
2. Seleccionar **Eliminar**.
3. Confirmar la acción en el cuadro de diálogo.

La acción `POST /Notificacion/Delete` obtiene primero el registro para validar la propiedad de su evento y, si la validación es satisfactoria, lo elimina. La interfaz advierte que esta acción no se puede deshacer.

## Visualización pública

Las notificaciones de un evento publicado se muestran en su página pública (`/eventos/{slug}`) mediante un botón con una campana. El control se presenta únicamente cuando el evento tiene notificaciones.

Al seleccionar la campana, se despliega un panel que contiene:

- La cantidad total de notificaciones.
- El mensaje de cada notificación.
- La fecha y hora de creación, en formato `dd/MM/yyyy HH:mm`.

Las notificaciones se ordenan de la más reciente a la más antigua. El panel admite desplazamiento vertical cuando supera su altura máxima, evitando que afecte la navegación de la página.

Para no exponer datos de administración, la vista pública utiliza `NotificacionPublicaVM`, que solo contiene el mensaje y la fecha de cada registro.

## Arquitectura

| Capa | Componente | Responsabilidad |
| --- | --- | --- |
| Presentación | `Views/Notificacion/Index.cshtml` y `Create.cshtml` | Lista, formulario de creación/edición, contador de caracteres y confirmación de eliminación. |
| Controlador | `NotificacionController` | Recibe las solicitudes HTTP, muestra errores de validación y redirige al listado correspondiente. |
| Servicio | `NotificacionService` | Aplica las reglas de negocio y autorización mediante `IUsuarioActualService` e `IEventoRepository`. |
| Persistencia | `NotificacionRepository` | Ejecuta las operaciones CRUD con `AppDbContext`. |
| Vista pública | `EventoRepository`, `EventoService`, `EventoPublicoVM` y `_NotificacionesEvento.cshtml` | Carga, prepara y presenta las notificaciones asociadas a un evento público. |

Las respuestas entre capas utilizan `ResultadoOperacion` y `ResultadoOperacion<T>`, permitiendo devolver tanto el resultado de la operación como un mensaje apto para la interfaz.

## Errores esperados

- Si el evento no existe, no está publicado o pertenece a otro usuario, la operación se rechaza como no autorizada.
- Si la notificación solicitada no existe, no se permite editarla ni eliminarla.
- Si el mensaje no cumple las validaciones del modelo, el formulario se vuelve a mostrar con los errores correspondientes.
- Si ocurre un error al persistir, se informa un mensaje de error y no se redirige como si la operación hubiera finalizado correctamente.
