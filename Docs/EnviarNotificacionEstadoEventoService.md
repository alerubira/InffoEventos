# EnviarNotificacionEstadoEventoService

## Descripción

`EnviarNotificacionEstadoEventoService` es el servicio encargado de enviar una notificación por correo electrónico al organizador de un evento cuando su estado ha sido modificado.

El servicio centraliza:

* La construcción del asunto del correo.
* La construcción del contenido HTML del correo.
* La personalización del mensaje según el estado del evento.
* El envío del correo mediante `IEmailService`.
* El manejo de errores producidos durante el envío.

La modificación del estado del evento **no es responsabilidad de este servicio**. El cambio de estado se realiza desde `EventoService`, que posteriormente utiliza este servicio para notificar al organizador.

---

## Namespace

```csharp
namespace InffoEventos.Services
```

---

## Dependencias

El servicio utiliza `IEmailService` para realizar el envío del correo electrónico.

```csharp
private readonly IEmailService _emailService;
```

La dependencia es recibida mediante inyección de dependencias:

```csharp
public EnviarNotificacionEstadoEventoService(IEmailService emailService)
{
    _emailService = emailService;
}
```

---

## Interfaz

El servicio implementa:

```csharp
IEnviarNotificacionEstadoEventoService
```

Esto permite que `EventoService` dependa de una abstracción y no de la implementación concreta.

---

# EnviarNotificacionOrganizadorAsync

## Descripción

Método público encargado de enviar al organizador la notificación correspondiente al nuevo estado del evento.

### Firma

```csharp
public async Task<ResultadoOperacion> EnviarNotificacionOrganizadorAsync(
    string titulo,
    EstadoEvento estado,
    string email)
```

### Parámetros

| Parámetro | Tipo           | Descripción                                      |
| --------- | -------------- | ------------------------------------------------ |
| `titulo`  | `string`       | Título del evento.                               |
| `estado`  | `EstadoEvento` | Nuevo estado asignado al evento.                 |
| `email`   | `string`       | Dirección de correo electrónico del organizador. |

---

## Funcionamiento

El método primero construye el correo utilizando:

```csharp
var (asunto, cuerpo) = ConstruirEmailNotificacionEstado(titulo, estado);
```

Posteriormente utiliza `IEmailService` para enviar el correo:

```csharp
await _emailService.EnviarEmailAsync(
    email,
    asunto,
    cuerpo
);
```

El envío se encuentra dentro de un bloque `try/catch` para evitar que un error en el sistema de correo impida continuar con el flujo principal de modificación del evento.

Si ocurre una excepción, devuelve:

```csharp
ResultadoOperacion.Fail(
    "No se pudo enviar el correo electrónico al Usuario."
);
```

Si el envío es exitoso:

```csharp
return ResultadoOperacion.Ok(MensajesSistema.EXITO);
```

---

# Construcción del correo

## ConstruirEmailNotificacionEstado

Método privado encargado de construir el asunto y cuerpo HTML del correo según el estado del evento.

### Firma

```csharp
private (string Asunto, string Cuerpo) ConstruirEmailNotificacionEstado(
    string titulo,
    EstadoEvento estado)
```

El método devuelve una tupla compuesta por:

```text
Asunto
Cuerpo
```

El cuerpo del correo utiliza HTML y estilos inline para mantener una presentación visual consistente en clientes de correo electrónico.

---

# Estados contemplados

Actualmente se generan mensajes específicos para los siguientes estados:

## Publicado

Asunto:

```text
Su evento ha sido publicado - {titulo}
```

El correo informa al organizador que el evento fue publicado correctamente y que ya se encuentra disponible para los usuarios de InffoEventos.

Se utiliza una sección visual de confirmación para destacar el estado.

---

## Vencido

Asunto:

```text
Su evento ha finalizado - {titulo}
```

El correo informa que el evento alcanzó su fecha de realización y pasó al estado `Vencido`.

Se indica que deja de considerarse un evento vigente dentro de la plataforma.

---

## Cancelado

Asunto:

```text
Su evento ha sido cancelado - {titulo}
```

El organizador recibe una notificación indicando que su evento fue marcado como `Cancelado` por un administrador de InffoEventos.

El mensaje informa que el evento ya no se encuentra disponible como evento activo.

---

## Suspendido momentáneamente

Asunto:

```text
Suspensión temporal de su evento - {titulo}
```

El correo informa que el evento fue suspendido temporalmente por un administrador.

También aclara que la suspensión es temporal y no implica necesariamente la cancelación definitiva del evento.

---

## Otros estados

Si el método recibe un estado que no tiene un mensaje específico, se utiliza un mensaje genérico:

```text
Actualización del estado de su evento - {titulo}
```

Esto se implementa mediante el caso `default` del `switch`.

Permite que el servicio continúe funcionando si posteriormente se agregan nuevos valores al enum `EstadoEvento`.

---

# Nombre amigable del estado

El método:

```csharp
private string ObtenerNombreEstado(EstadoEvento estado)
```

se utiliza para transformar los nombres técnicos del enum en textos más apropiados para mostrar al usuario.

Por ejemplo:

```csharp
EstadoEvento.Suspendido_Momentaneamente
```

se muestra como:

```text
Suspendido momentáneamente
```

La conversión se realiza mediante un `switch expression`:

```csharp
return estado switch
{
    EstadoEvento.Publicado => "Publicado",
    EstadoEvento.Vencido => "Vencido",
    EstadoEvento.Cancelado => "Cancelado",
    EstadoEvento.Suspendido_Momentaneamente => "Suspendido momentáneamente",
    _ => estado.ToString()
};
```

---

# Flujo de actualización del estado

El servicio de notificación es utilizado desde `EventoService`.

El flujo general es:

```text
Administrador
      │
      ▼
EventoController
      │
      ▼
EventoService
      │
      ├── Validar estado
      │
      ├── Obtener evento
      │
      ├── Modificar estado
      │
      ├── Guardar evento
      │
      ▼
EnviarNotificacionEstadoEventoService
      │
      ├── Construir asunto
      │
      ├── Construir cuerpo HTML
      │
      └── Enviar correo
             │
             ▼
         IEmailService
```

---

# Relación con la actualización del evento

La actualización del estado se realiza previamente en `EventoService`.

Ejemplo:

```csharp
evento.estadoEvento = vm.estadoEvento;

var edit = await _eventoRepository.ActualizarEventoAsync(evento);

if (!edit)
{
    return ResultadoOperacion.Fail(
        MensajesSistema.ErrorAlGuardar
    );
}
```

Una vez confirmado que el estado fue guardado correctamente, `EventoService` solicita el envío de la notificación:

```csharp
var enviarEmail = await _enviarNotificacionEstado
    .EnviarNotificacionOrganizadorAsync(
        evento.titulo,
        evento.estadoEvento,
        evento.Usuario.email
    );
```

---

# Manejo de errores del correo

El envío del correo se considera una operación posterior a la modificación del estado.

Por lo tanto, un fallo en el envío del correo **no debe revertir el estado del evento**.

El flujo es:

```text
Modificar estado
      │
      ▼
Guardar en BD
      │
      ├── Error → No se modifica el estado
      │
      ▼
Estado modificado correctamente
      │
      ▼
Enviar notificación
      │
      ├── Error → Estado permanece modificado
      │             Administrador puede detectar
      │             que la notificación no fue enviada
      │
      ▼
Notificación enviada
```

Esto permite mantener la modificación realizada por el administrador y, al mismo tiempo, informar que la notificación no pudo enviarse.

El administrador puede posteriormente realizar el envío manual de la comunicación al organizador.

---

# Responsabilidades

## EventoService

Es responsable de:

* Validar el nuevo estado.
* Obtener el evento.
* Modificar `estadoEvento`.
* Persistir el cambio.
* Obtener los datos del organizador.
* Solicitar el envío de la notificación.

## EnviarNotificacionEstadoEventoService

Es responsable de:

* Determinar el contenido del correo según el estado.
* Construir el asunto.
* Construir el cuerpo HTML.
* Enviar la notificación al organizador.
* Informar si el envío fue exitoso o falló.

## IEmailService

Es responsable de la infraestructura de envío del correo electrónico.

---

# Consideraciones

El servicio utiliza `EstadoEvento` directamente, evitando trabajar con valores numéricos para determinar el contenido de las notificaciones.

Esto permite mantener el código más legible:

```csharp
EstadoEvento.Publicado
```

en lugar de:

```csharp
4
```

Además, la construcción del correo está encapsulada dentro del servicio, evitando que `EventoService` tenga que conocer los detalles HTML de las notificaciones.
