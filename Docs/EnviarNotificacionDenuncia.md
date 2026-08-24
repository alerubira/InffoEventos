---
title: EnviarNotificacionDenuncia
---

# EnviarNotificacionDenuncia

## Descripción

El módulo `EnviarNotificacionDenuncia` gestiona las notificaciones por
correo electrónico asociadas a una denuncia de un evento.

Su objetivo es permitir que un administrador:

-   Notifique al denunciante el resultado de la revisión de su denuncia.
-   Notifique al responsable del evento que se recibió una denuncia.
-   Informe al responsable que el evento fue deshabilitado
    temporalmente.
-   En el caso de la notificación al responsable, actualice el estado de
    la denuncia y del evento.

Los formularios para ejecutar estas acciones se encuentran incorporados
en la vista de detalle de una denuncia.

------------------------------------------------------------------------

# Controller

## `EnviarNotificacionDenunciaController`

El controller está protegido mediante la política:

``` csharp
[Authorize(Policy = "Administrador")]
```

Por lo tanto, las acciones de este controller solamente pueden ser
ejecutadas por usuarios con permisos de administrador.

El controller recibe mediante inyección de dependencias:

``` csharp
IEnviarNotificacionDenunciaService
```

y delega en el servicio toda la lógica relacionada con las
notificaciones.

## Acción `NotificarDenunciante`

``` csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> NotificarDenunciante(int idDenuncia)
```

### Función

Envía un correo electrónico al usuario que realizó la denuncia
informándole el resultado de la revisión.

### Flujo

1.  Recibe el `idDenuncia`.
2.  Invoca `EnviarNotificacionDenuncianteAsync`.
3.  Si ocurre un error, almacena el mensaje en `TempData["Error"]`.
4.  Si la operación es exitosa, almacena el mensaje en
    `TempData["Exito"]`.
5.  En ambos casos redirige a la vista `Get` del controller `Denuncia`.

------------------------------------------------------------------------

## Acción `NotificarDenunciado`

``` csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> NotificarDenunciado(int idDenuncia)
```

### Función

Notifica al responsable del evento que se recibió una denuncia
relacionada con su evento.

Además, el servicio asociado a esta acción:

-   Marca la denuncia como inactiva.
-   Cambia el estado del evento.
-   Guarda ambos cambios dentro de una transacción de base de datos.

### Flujo

1.  Recibe el `idDenuncia`.
2.  Invoca `EnviarNotificacionDenunciadoAsync`.
3.  Si ocurre un error, almacena el mensaje en `TempData["Error"]`.
4.  Si la operación es exitosa, almacena el mensaje en
    `TempData["Exito"]`.
5.  Redirige a la vista de detalle de la denuncia.

------------------------------------------------------------------------

# Servicio

## `EnviarNotificacionDenunciaService`

Implementa:

``` csharp
IEnviarNotificacionDenunciaService
```

### Dependencias

El servicio utiliza:

``` csharp
IEmailService
IDenunciaService
IEventoService
AppDbContext
```

### Responsabilidad de cada dependencia

  -----------------------------------------------------------------------
  Dependencia                         Responsabilidad
  ----------------------------------- -----------------------------------
  `IEmailService`                     Enviar los correos electrónicos

  `IDenunciaService`                  Obtener y modificar denuncias

  `IEventoService`                    Obtener la información completa del
                                      evento

  `AppDbContext`                      Administrar la transacción y
                                      guardar los cambios de estado
  -----------------------------------------------------------------------

------------------------------------------------------------------------

# Notificar al denunciante

## `EnviarNotificacionDenuncianteAsync`

``` csharp
public async Task<ResultadoOperacion>
    EnviarNotificacionDenuncianteAsync(int idDenuncia)
```

### Flujo

1.  Obtiene la denuncia mediante `IDenunciaService`.
2.  Verifica que la denuncia exista.
3.  Obtiene el email del denunciante.
4.  Verifica que el email esté informado.
5.  Obtiene el evento asociado a la denuncia.
6.  Construye el correo mediante `ConstruirEmailDenunciante`.
7.  Envía el correo mediante `IEmailService`.
8.  Si el correo se envía correctamente, ejecuta `EditarDenuncia`.
9.  Si la modificación falla, devuelve un resultado de error.
10. Si todo finaliza correctamente, devuelve `ResultadoOperacion.Ok`.

### Información enviada

El correo al denunciante contiene:

-   Nombre del evento.
-   Tipo de denuncia.
-   Fecha de la denuncia.
-   Descripción de la denuncia.
-   Resultado de la revisión.

No se informa al denunciante ningún dato del responsable del evento.

------------------------------------------------------------------------

# Notificar al responsable del evento

## `EnviarNotificacionDenunciadoAsync`

``` csharp
public async Task<ResultadoOperacion>
    EnviarNotificacionDenunciadoAsync(int idDenuncia)
```

### Flujo

1.  Obtiene la denuncia.
2.  Obtiene el evento asociado.
3.  Obtiene el email del usuario responsable del evento.
4.  Verifica que exista un email.
5.  Construye el correo mediante `ConstruirEmailDenunciado`.
6.  Envía el correo.
7.  Si el correo se envía correctamente, inicia una transacción de base
    de datos.
8.  Marca la denuncia como inactiva.
9.  Cambia el estado del evento.
10. Guarda los cambios.
11. Confirma la transacción.
12. Si ocurre un error durante la actualización, realiza rollback.

La transacción se realiza utilizando:

``` csharp
await using var transaction =
    await _context.Database.BeginTransactionAsync();
```

y se confirma mediante:

``` csharp
await transaction.CommitAsync();
```

En caso de error:

``` csharp
await transaction.RollbackAsync();
```

------------------------------------------------------------------------

# Estados modificados

Cuando se notifica al responsable del evento, la denuncia se marca como
inactiva:

``` csharp
denuncia.Datos.activa = false;
```

El evento debe pasar al estado correspondiente a una suspensión
temporal.

Actualmente el enum `EstadoEvento` contempla:

``` csharp
Suspendido_Momentaneamente = 7
```

Por lo tanto, el estado que corresponde al flujo de denuncia es:

``` csharp
evento.Datos.estadoEvento =
    EstadoEvento.Suspendido_Momentaneamente;
```

Este estado representa que el evento fue deshabilitado temporalmente y
no implica que haya sido cancelado definitivamente.

La habilitación posterior queda bajo responsabilidad del administrador.

------------------------------------------------------------------------

# Construcción de emails

## `ConstruirEmailDenunciante`

Construye el correo dirigido a la persona que realizó la denuncia.

### Asunto

El asunto utiliza el título del evento:

``` text
Resultado de su denuncia - {evento.titulo}
```

### Contenido

El correo informa que la revisión de la denuncia finalizó y que la
denuncia no fue considerada procedente.

Incluye una sección con los datos de la denuncia:

-   Evento.
-   Tipo de denuncia.
-   Fecha.
-   Descripción.

------------------------------------------------------------------------

## `ConstruirEmailDenunciado`

Construye el correo dirigido al responsable del evento.

### Asunto

``` text
Aviso de suspensión temporal del evento - {evento.titulo}
```

### Contenido

El correo informa:

-   Que se recibió una denuncia relacionada con el evento.
-   Que el evento fue deshabilitado temporalmente como medida
    preventiva.
-   Los datos de la denuncia.
-   El motivo informado en la denuncia.
-   Que el responsable puede revisar y modificar el contenido del
    evento.
-   Que puede solicitar una nueva revisión.
-   Que la habilitación no es automática.
-   Que la habilitación queda sujeta a la evaluación y aprobación de un
    administrador.

### Información que no se envía

El correo al responsable del evento no incluye:

``` text
emailDenunciante
```

ni otros datos que permitan identificar al denunciante.

------------------------------------------------------------------------

# Formularios en la vista de Denuncia

Las acciones se incorporan directamente en la vista de detalle de la
denuncia.

## Notificar al denunciante

``` html
<form asp-controller="EnviarNotificacionDenuncia"
      asp-action="NotificarDenunciante"
      method="post">

    <input type="hidden"
           name="idDenuncia"
           value="@Model.idDenuncia" />

    <button type="submit"
            class="btn btn-primary"
            onclick="return confirm('¿Desea notificar al denunciante el resultado de su denuncia?');">

        <i class="bi bi-envelope-check me-1"></i>
        Notificar al denunciante

    </button>
</form>
```

### Características

-   Método HTTP: `POST`.
-   Controller: `EnviarNotificacionDenuncia`.
-   Action: `NotificarDenunciante`.
-   Envía el `idDenuncia`.
-   Solicita confirmación antes de enviar.
-   Utiliza el estilo `btn-primary`.
-   Utiliza el ícono `bi-envelope-check`.

------------------------------------------------------------------------

## Notificar al responsable

``` html
<form asp-controller="EnviarNotificacionDenuncia"
      asp-action="NotificarDenunciado"
      method="post">

    <input type="hidden"
           name="idDenuncia"
           value="@Model.idDenuncia" />

    <button type="submit"
            class="btn btn-warning"
            onclick="return confirm('¿Desea notificar al denunciado y suspender momentaneamente el Evento?');">

        <i class="bi bi-megaphone me-1"></i>
        Notificar al denunciado

    </button>
</form>
```

### Características

-   Método HTTP: `POST`.
-   Controller: `EnviarNotificacionDenuncia`.
-   Action: `NotificarDenunciado`.
-   Envía el `idDenuncia`.
-   Solicita confirmación antes de ejecutar.
-   Utiliza `btn-warning` para diferenciar la acción.
-   Utiliza el ícono `bi-megaphone`.
-   La acción desencadena la notificación y el cambio de estados.

------------------------------------------------------------------------

# Flujo general

``` text
Administrador
     |
     v
Vista de detalle de Denuncia
     |
     +------------------------------+
     |                              |
     v                              v
Notificar denunciante       Notificar responsable
     |                              |
     v                              v
Enviar email                  Enviar email
     |                              |
     v                              v
Actualizar denuncia          Iniciar transacción
                                     |
                                     v
                              Denuncia = inactiva
                                     |
                                     v
                              Evento = suspendido
                                     |
                                     v
                              Guardar cambios
                                     |
                                     v
                                  Commit
```

------------------------------------------------------------------------

# Manejo de errores

El controller utiliza `TempData` para informar el resultado de las
operaciones:

``` csharp
TempData["Error"] = resultado.Mensaje;
```

cuando la operación falla.

Cuando la operación es exitosa:

``` csharp
TempData["Exito"] = resultado.Mensaje;
```

Luego se redirige a:

``` csharp
RedirectToAction("Get", "Denuncia", new { idDenuncia });
```

Esto permite mostrar el resultado de la operación en la vista de detalle
de la denuncia.

------------------------------------------------------------------------

# Consideraciones importantes

## Envío de email y transacción

El envío del correo y la transacción de base de datos son operaciones
independientes.

En `EnviarNotificacionDenunciadoAsync`, primero se envía el correo y
posteriormente se inicia la transacción para actualizar los estados.

Por este motivo, si el correo se envía correctamente pero la
actualización de la base de datos falla, el responsable puede haber
recibido el aviso aunque los estados no se hayan actualizado.

El código informa esta situación mediante un mensaje de error
específico:

``` text
No se pudieron actualizar los estados de la denuncia y del Evento, pero se envio el email.
```

## Suspensión temporal

La suspensión del evento no representa una cancelación definitiva.

El estado:

``` csharp
EstadoEvento.Suspendido_Momentaneamente
```

permite distinguir un evento suspendido temporalmente de uno cancelado.

La modificación del contenido por parte del organizador no implica
automáticamente la publicación del evento. La habilitación posterior
queda sujeta a la revisión y aprobación de un administrador.
