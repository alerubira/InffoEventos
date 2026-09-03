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
7. El suscriptor se crea o recupera y se vincula al evento.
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
