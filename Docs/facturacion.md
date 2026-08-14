# Funcionalidad: Envío de factura de pago de evento y pago por cantidad de Auspiciantes

## 1. Objetivo

Esta funcionalidad permite que un usuario con permisos de **Administrador** adjunte una factura correspondiente a un `PagoEvento o PagoAuspiciante` y la envíe por correo electrónico al organizador del evento.

El proceso completo es:

1. El administrador adjunta la factura desde el detalle del pago.
2. `FacturacionController` recibe el archivo y el identificador del pago.
3. Se valida que el archivo exista y no esté vacío.
4. El archivo se convierte de `IFormFile` a `byte[]`.
5. `IEnviarFacturaService` recibe los datos.
6. `EnviarFacturaService` obtiene el pago y sus relaciones.
7. Se obtiene el organizador asociado al evento.
8. Se valida el email del organizador.
9. Se construye el correo HTML con los datos del pago.
10. `IEmailService` envía el correo con la factura como archivo adjunto.
11. Si el envío fue exitoso, se ejecuta `ModificarPagoEvento(idPago)`.
12. El controlador informa el resultado mediante `TempData` y vuelve al detalle del pago.

---

## 2. Arquitectura

La funcionalidad está dividida en tres niveles principales:

```text
Vista / Formulario
       |
       v
FacturacionController
       |
       v
IEnviarFacturaService
       |
       v
EnviarFacturaService
       |
       +--------------------+
       |                    |
       v                    v
IPagoEventoService     IEmailService
       |                    |
       v                    v
Obtener / modificar    Enviar email
PagoEvento             con adjunto
```

La separación de responsabilidades permite que el controlador se ocupe de HTTP y navegación, el servicio de facturación de la lógica de negocio y `IEmailService` del envío de correo.

---

# 3. Autorización

El controlador está protegido con la política:

```csharp
[Authorize(Policy = "Administrador")]
public class FacturacionController : Controller
```

Por lo tanto, las acciones de `FacturacionController` solamente pueden ser ejecutadas por usuarios autorizados mediante la política `Administrador`.

La autorización se aplica al controlador completo, por lo que no es necesario repetir el atributo `[Authorize]` en cada acción.

---

# 4. FacturacionController

La acción que inicia el proceso es:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EnviarFacturaPagoEvento(
    int idPago,
    IFormFile archivo)
```

Recibe:

- `idPago`: identificador del `PagoEvento`.
- `archivo`: factura seleccionada por el administrador.

La acción es `POST` porque modifica el estado del sistema y realiza una operación de envío.

---

## 4.1 Protección CSRF

La acción utiliza:

```csharp
[ValidateAntiForgeryToken]
```

Esto protege la operación contra ataques **Cross-Site Request Forgery (CSRF)**.

El formulario que realiza el POST debe incluir el token antifalsificación generado por ASP.NET Core.

Ejemplo:

```cshtml
<form asp-controller="Facturacion"
      asp-action="EnviarFacturaPagoEvento"
      method="post"
      enctype="multipart/form-data">

    @Html.AntiForgeryToken()

    <input type="hidden"
           name="idPago"
           value="@Model.idPago" />

    <input type="file"
           name="archivo"
           required />

    <button type="submit">
        Enviar factura
    </button>
</form>
```

El atributo:

```html
enctype="multipart/form-data"
```

es obligatorio para enviar archivos mediante un formulario HTML.

---

# 5. Validación inicial del archivo

El controlador realiza una validación antes de llamar al servicio:

```csharp
if (archivo == null || archivo.Length == 0)
{
    TempData["Error"] = "Debe adjuntar la factura.";
    return RedirectToAction("Get", "PagoEvento", new { idPago });
}
```

Se controlan dos situaciones:

- No se recibió ningún archivo.
- Se recibió un archivo con tamaño cero.

Si ocurre alguna de ellas, el servicio no se ejecuta.

El usuario vuelve al detalle del pago y el mensaje se transporta mediante `TempData`.

---

# 6. Conversión del archivo a byte[]

Una vez validado el archivo, se copia a memoria:

```csharp
using var memoryStream = new MemoryStream();

await archivo.CopyToAsync(memoryStream);

byte[] archivoBytes = memoryStream.ToArray();
```

El flujo es:

```text
IFormFile
   |
   v
MemoryStream
   |
   v
byte[]
```

El archivo no se guarda físicamente en el servidor. Se mantiene en memoria durante el procesamiento y luego se entrega al servicio de correo.

---

# 7. Invocación del servicio

El controlador delega la lógica de negocio mediante:

```csharp
var resultado = await _enviarFacturaService
    .EnviarFacturaPagoEventoAsync(
        idPago,
        archivoBytes,
        archivo.FileName);
```

El controlador no realiza directamente:

- La búsqueda del pago.
- La búsqueda del evento.
- La búsqueda del organizador.
- La obtención del email.
- La construcción del correo.
- El envío del email.
- La modificación del pago.

Todas esas tareas pertenecen al servicio.

---

# 8. Interfaz IEnviarFacturaService

La interfaz define dos operaciones:

```csharp
public interface IEnviarFacturaService
{
    Task<ResultadoOperacion> EnviarFacturaPagoEventoAsync(
        int idPago,
        byte[] archivo,
        string nombreArchivo);

    Task<ResultadoOperacion> EnviarFacturaPagoAuspicianteAsync(
        int idPago,
        byte[] archivo,
        string nombreArchivo);
}
```

Actualmente existen dos flujos previstos.

### Pago de evento

```text
EnviarFacturaPagoEventoAsync
```

Se utiliza para enviar facturas relacionadas con `PagoEvento`.

### Pago de auspiciante

```text
EnviarFacturaPagoAuspicianteAsync
```

Está preparado para implementar posteriormente el envío de facturas de pagos de auspiciantes.

---

# 9. EnviarFacturaService

La implementación concreta es:

```csharp
public class EnviarFacturaService : IEnviarFacturaService
```

Recibe dos dependencias:

```csharp
private readonly IEmailService _emailService;
private readonly IPagoEventoService _pagoEventoService;
```

## IEmailService

Se utiliza para enviar el correo y su archivo adjunto.

## IPagoEventoService

Se utiliza para obtener y modificar el pago del evento.

La clase `EnviarFacturaService` coordina ambas dependencias para completar el proceso.

---

# 10. Obtención del pago

El primer paso del método es:

```csharp
var pagoEvento =
    await _pagoEventoService.ObtenerPagoEventoPorId(idPago);
```

Para construir correctamente el email se necesita información relacionada con el pago.

La estructura necesaria es conceptualmente:

```text
PagoEvento
   |
   +-- Evento
   |      |
   |      +-- Usuario
   |             |
   |             +-- email
   |
   +-- TipoPagoEvento
          |
          +-- CantidadMeses
```

Por lo tanto, `ObtenerPagoEventoPorId` debe cargar las relaciones necesarias para que estas propiedades estén disponibles cuando el servicio las utilice.

---

# 11. Validación del pago

Después de obtener el resultado se verifica:

```csharp
if (!pagoEvento.Exito || pagoEvento.Datos == null)
{
    return ResultadoOperacion.Fail(
        MensajesSistema.ObjetoNoEncontrado);
}
```

El proceso termina si:

- La consulta falló.
- No se encontró el pago.
- `Datos` es `null`.

Si la búsqueda es correcta:

```csharp
var pago = pagoEvento.Datos;
```

A partir de este punto el resto del flujo trabaja con `PagoEvento`.

---

# 12. Obtención del organizador

El organizador se obtiene mediante las relaciones del pago:

```csharp
var organizador = pago.Evento?.Usuario;
```

La navegación es:

```text
PagoEvento
    |
    v
Evento
    |
    v
Usuario
    |
    v
email
```

Se utiliza `?.` para evitar una excepción si el evento no existe.

---

# 13. Validación del organizador

Se valida que exista el usuario:

```csharp
if (organizador == null)
{
    return ResultadoOperacion.Fail(
        MensajesSistema.ObjetoNoEncontrado);
}
```

Si no existe organizador, no existe un destinatario válido para el correo.

---

# 14. Obtención y validación del email

Se obtiene:

```csharp
var emailOrganizador = organizador.email;
```

Luego se valida:

```csharp
if (string.IsNullOrWhiteSpace(emailOrganizador))
{
    return ResultadoOperacion.Fail(
        "El organizador no tiene un email registrado.");
}
```

Esto evita intentar enviar el correo con una dirección vacía o inválida a nivel básico.

---

# 15. Validación del archivo en el servicio

Aunque el controlador ya valida el archivo, el servicio vuelve a comprobarlo:

```csharp
if (archivo == null || archivo.Length == 0)
{
    return ResultadoOperacion.Fail(
        "No se recibió el archivo de la factura.");
}
```

Esta segunda validación mantiene protegido al servicio aunque posteriormente sea utilizado desde otro punto de la aplicación sin pasar por el controlador actual.

---

# 16. Validación del nombre del archivo

También se valida:

```csharp
if (string.IsNullOrWhiteSpace(nombreArchivo))
{
    return ResultadoOperacion.Fail(
        "El archivo de la factura no tiene un nombre válido.");
}
```

El nombre se utiliza posteriormente para identificar el archivo adjunto en el correo.

---

# 17. Construcción del correo

Con todos los datos validados se ejecuta:

```csharp
var email = ConstruirEmailFacturaPagoEvento(pago);
```

El método devuelve una tupla:

```csharp
(string Asunto, string Cuerpo)
```

Esto permite separar la construcción del contenido del email de la lógica que realiza el envío.

---

# 18. Datos del correo

El correo contiene:

- Número de pago.
- Evento.
- Fecha del pago.
- Concepto del pago.
- Importe final.
- Factura como archivo adjunto.

El asunto se genera como:

```csharp
$"Comprobante de pago #{pago.idPago} - InffoEventos"
```

Ejemplo:

```text
Comprobante de pago #125 - InffoEventos
```

---

# 19. Nombre del evento

Se obtiene mediante:

```csharp
var nombreEvento =
    pago.Evento?.titulo ?? "Evento no disponible";
```

Si el evento existe se utiliza su título.

Si no existe, se utiliza:

```text
Evento no disponible
```

Esto evita que la construcción del correo dependa de que el título exista necesariamente.

---

# 20. Concepto del pago

El concepto se genera con:

```csharp
var tipoPago = pago.TipoPagoEvento?.CantidadMeses != null
    ? $"{pago.TipoPagoEvento.CantidadMeses} mes(es)"
    : "Pago de evento";
```

Si `CantidadMeses` existe, el correo muestra la cantidad correspondiente.

Por ejemplo:

```text
3 mes(es)
```

Si no existe la información del tipo de pago:

```text
Pago de evento
```

---

# 21. Fecha del pago

La fecha se presenta utilizando:

```csharp
{pago.fechaPago:dd/MM/yyyy HH:mm}
```

Por ejemplo:

```text
13/08/2026 11:30
```

---

# 22. Importe

El importe enviado al correo es:

```csharp
pago.importeFinal
```

Se muestra con dos decimales mediante:

```csharp
${pago.importeFinal:N2}
```

El formato final de separadores depende de la cultura configurada para la aplicación.

---

# 23. Estructura del correo HTML

El cuerpo se genera como HTML y contiene una tabla con los datos principales del pago.

La estructura general es:

```text
Comprobante de pago

Saludo

Mensaje indicando que se adjunta el comprobante

Datos del pago
    - Número de pago
    - Evento
    - Fecha del pago
    - Concepto
    - Importe

Indicación sobre el archivo adjunto

Mensaje de agradecimiento

Firma de InffoEventos
```

El cuerpo se envía como contenido HTML a través de `IEmailService`.

---

# 24. Envío del email

El envío se realiza mediante:

```csharp
await _emailService.EnviarEmailConAdjuntoAsync(
    emailOrganizador,
    email.Asunto,
    email.Cuerpo,
    archivo,
    nombreArchivo);
```

Los parámetros representan:

| Parámetro | Contenido |
|---|---|
| `emailOrganizador` | Destinatario |
| `email.Asunto` | Asunto del mensaje |
| `email.Cuerpo` | HTML del email |
| `archivo` | Bytes de la factura |
| `nombreArchivo` | Nombre del adjunto |

`EnviarFacturaService` no necesita conocer cómo funciona el servidor SMTP ni la infraestructura concreta del correo. Esa responsabilidad pertenece a `IEmailService`.

---

# 25. Manejo de errores del envío

El envío está protegido mediante `try/catch`:

```csharp
try
{
    await _emailService.EnviarEmailConAdjuntoAsync(
        emailOrganizador,
        email.Asunto,
        email.Cuerpo,
        archivo,
        nombreArchivo);
}
catch (Exception)
{
    return ResultadoOperacion.Fail(
        "No se pudo enviar la factura por correo electrónico.");
}
```

Si `IEmailService` lanza una excepción:

```text
Error de email
     |
     v
ResultadoOperacion.Fail
     |
     v
Controller
     |
     v
TempData["Error"]
```

En este escenario **no se ejecuta `ModificarPagoEvento`**.

Esto es importante porque el pago no debe marcarse como procesado si la factura no pudo ser enviada.

---

# 26. Modificación del pago

Solamente después de que el correo se haya enviado correctamente se ejecuta:

```csharp
var resultadoModificacion =
    await _pagoEventoService.ModificarPagoEvento(idPago);
```

El orden de las operaciones es intencional:

```text
Obtener pago
     |
     v
Validar datos
     |
     v
Construir email
     |
     v
Enviar factura
     |
     v
Modificar pago
```

La modificación del pago ocurre después del envío.

---

# 27. Error al modificar el pago

El resultado se valida mediante:

```csharp
if (!resultadoModificacion.Exito)
{
    return ResultadoOperacion.Fail(
        resultadoModificacion.Mensaje ??
        "No se pudo modificar el estado del pago.");
}
```

En este punto existe una consideración importante: si el email ya fue enviado y posteriormente falla la modificación del pago, el organizador puede haber recibido la factura aunque la operación completa sea reportada como fallida.

Por lo tanto, este caso debe distinguirse conceptualmente de un error de envío de correo.

---

# 28. Resultado exitoso

Cuando el email se envió correctamente y la modificación del pago también fue exitosa:

```csharp
return ResultadoOperacion.Ok(
    "Factura enviada correctamente.");
```

El resultado vuelve al controlador con `Exito = true`.

---

# 29. Respuesta del controlador

Si el servicio devuelve un error:

```csharp
if (!resultado.Exito)
{
    TempData["Error"] = resultado.Mensaje;
    return RedirectToAction(
        "Get",
        "PagoEvento",
        new { idPago });
}
```

Si todo fue correcto:

```csharp
TempData["Exito"] =
    "La factura fue enviada correctamente.";

return RedirectToAction(
    "Get",
    "PagoEvento",
    new { idPago });
```

En ambos casos se vuelve a:

```text
PagoEvento/Get?idPago={idPago}
```

---

# 30. Uso de TempData

Se utilizan dos claves:

```csharp
TempData["Error"]
```

para errores y:

```csharp
TempData["Exito"]
```

para operaciones exitosas.

El flujo es:

```text
POST Facturacion
      |
      v
TempData
      |
      v
Redirect
      |
      v
GET PagoEvento/Get
      |
      v
Vista
      |
      v
Mostrar mensaje
```

Esto permite mostrar el resultado después del `RedirectToAction`.

---

# 31. Flujo completo exitoso

```text
Administrador
     |
     | Selecciona factura
     v
FacturacionController
     |
     | Valida archivo
     v
IFormFile -> byte[]
     |
     v
IEnviarFacturaService
     |
     v
EnviarFacturaService
     |
     | ObtenerPagoEventoPorId
     v
PagoEvento
     |
     +--> Evento
     |      |
     |      +--> Usuario
     |             |
     |             +--> email
     |
     +--> TipoPagoEvento
            |
            +--> CantidadMeses
     |
     v
ConstruirEmailFacturaPagoEvento
     |
     v
IEmailService
     |
     | Email + factura adjunta
     v
Organizador
     |
     v
ModificarPagoEvento
     |
     v
ResultadoOperacion.Ok
     |
     v
FacturacionController
     |
     v
TempData["Exito"]
     |
     v
PagoEvento/Get
```

---

# 32. Flujo de error

## Archivo inexistente

```text
Controller
   |
   v
TempData["Error"]
   |
   v
Redirect -> PagoEvento/Get
```

## Pago inexistente

```text
Service
   |
   v
ResultadoOperacion.Fail
   |
   v
Controller
   |
   v
TempData["Error"]
```

## Organizador inexistente

```text
Service
   |
   v
ResultadoOperacion.Fail
```

## Email inexistente

```text
Service
   |
   v
ResultadoOperacion.Fail
```

## Error enviando correo

```text
IEmailService
   |
   v
Exception
   |
   v
ResultadoOperacion.Fail
```

## Error modificando pago

```text
Email enviado
   |
   v
ModificarPagoEvento
   |
   v
Error
   |
   v
ResultadoOperacion.Fail
```

---

# 33. Responsabilidades por componente

## FacturacionController

Responsable de:

- Recibir la petición HTTP.
- Aplicar autorización.
- Validar inicialmente el archivo.
- Convertir `IFormFile` a `byte[]`.
- Invocar `IEnviarFacturaService`.
- Utilizar `TempData`.
- Redireccionar al detalle del pago.

No debe contener la lógica de negocio relacionada con la búsqueda del organizador o la construcción del email.

## IEnviarFacturaService

Define el contrato de la funcionalidad de envío de facturas.

Permite desacoplar el controlador de la implementación concreta.

## EnviarFacturaService

Responsable de:

- Obtener el pago.
- Validar el resultado.
- Obtener el evento y organizador.
- Obtener y validar el email.
- Validar el archivo.
- Construir el email.
- Enviar el email.
- Modificar el pago después del envío.
- Retornar `ResultadoOperacion`.

## IPagoEventoService

Responsable de las operaciones relacionadas con `PagoEvento`, incluyendo:

```text
ObtenerPagoEventoPorId
ModificarPagoEvento
```

## IEmailService

Responsable de la infraestructura necesaria para enviar emails y adjuntos.

---

# 34. Relaciones necesarias en PagoEvento

Para que el flujo actual funcione correctamente, `ObtenerPagoEventoPorId` debe proporcionar las relaciones que utiliza el servicio.

Como mínimo:

```text
PagoEvento
 ├── Evento
 │    └── Usuario
 │         └── email
 │
 └── TipoPagoEvento
      └── CantidadMeses
```

Conceptualmente, la consulta debe incluir las relaciones equivalentes a:

```csharp
.Include(p => p.Evento)
    .ThenInclude(e => e.Usuario)
.Include(p => p.TipoPagoEvento)
```

La implementación exacta depende de cómo estén definidas las relaciones en `AppDbContext` y en los modelos.

---

# 35. Registro en inyección de dependencias

La implementación debe estar registrada en el contenedor de ASP.NET Core:

```csharp
builder.Services.AddScoped<IEnviarFacturaService, EnviarFacturaService>();
```

También deben estar registradas sus dependencias:

```csharp
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPagoEventoService, PagoEventoService>();
```

El objetivo es que ASP.NET Core pueda construir automáticamente:

```text
FacturacionController
       |
       v
IEnviarFacturaService
       |
       v
EnviarFacturaService
       |
       +--> IEmailService
       |
       +--> IPagoEventoService
```

---

# 36. Por qué la lógica está en un servicio

El controlador no debería encargarse de construir todo el proceso.

La implementación actual permite mantener esta separación:

```text
Controller
= HTTP + autorización + navegación

Service
= lógica de negocio

Repository / PagoEventoService
= acceso y operaciones sobre pagos

EmailService
= infraestructura de correo
```

Esto facilita:

- Mantenimiento.
- Pruebas unitarias.
- Reutilización.
- Cambios futuros en el proveedor de correo.
- Incorporación de nuevos tipos de facturas.

---

# 37. Facturas de auspiciantes

La interfaz ya contempla un segundo flujo:

```csharp
Task<ResultadoOperacion> EnviarFacturaPagoAuspicianteAsync(
    int idPago,
    byte[] archivo,
    string nombreArchivo);
```

Actualmente la implementación está preparada pero todavía no contiene la lógica de negocio:

```csharp
public async Task<ResultadoOperacion>
    EnviarFacturaPagoAuspicianteAsync(
        int idPago,
        byte[] archivo,
        string nombreArchivo)
{
    // Implementación pendiente
    return ResultadoOperacion.Ok();
}
```

La futura implementación debería seguir el mismo patrón:

```text
PagoAuspiciante
      |
      v
Evento
      |
      v
Organizador
      |
      v
Email
      |
      v
Construcción del comprobante
      |
      v
IEmailService
      |
      v
Actualizar estado del pago
```

La diferencia será el servicio y las entidades específicas de auspiciantes.

---

# 38. Consideraciones sobre el archivo

Actualmente la factura no se almacena permanentemente.

El recorrido es:

```text
IFormFile
   |
   v
MemoryStream
   |
   v
byte[]
   |
   v
IEmailService
   |
   v
Correo electrónico
```

Por lo tanto, el archivo no queda guardado en el servidor ni en la base de datos por esta funcionalidad.

Si en el futuro se necesita conservar una copia de la factura, deberá agregarse explícitamente un mecanismo de almacenamiento, por ejemplo:

- Sistema de archivos.
- Almacenamiento de objetos.
- Base de datos.
- Servicio externo de almacenamiento.

---

# 39. Consideraciones sobre tamaño del archivo

Como el archivo se convierte completamente a `byte[]`, el contenido queda cargado en memoria durante el proceso.

Por este motivo, si posteriormente se permite subir archivos grandes, debería establecerse un límite de tamaño apropiado.

La validación actual solamente controla:

```csharp
archivo == null
```

y:

```csharp
archivo.Length == 0
```

No existe en el código mostrado una validación específica de tamaño máximo ni de extensión o MIME type.

Si se requiere mayor control, esas validaciones deberían incorporarse antes del envío.

---

# 40. Consideraciones de seguridad del archivo

El código actual valida la existencia del archivo y su nombre, pero no valida explícitamente:

- Extensión permitida.
- MIME type.
- Tamaño máximo.
- Contenido real del archivo.

Si la aplicación debe aceptar únicamente determinados formatos de factura, por ejemplo PDF, debería agregarse una política de validación específica.

También conviene evitar confiar exclusivamente en `FileName` para determinar el tipo real del archivo.

---

# 41. Importante: orden de actualización

La lógica actual utiliza este orden:

```text
1. Enviar email
2. Modificar pago
```

Esto tiene una ventaja importante: si el email falla, el pago no se modifica.

Sin embargo, no existe una transacción única entre un servidor de correo externo y la base de datos.

Por lo tanto, puede existir este escenario:

```text
Email enviado correctamente
        |
        v
ModificarPagoEvento falla
        |
        v
Resultado = Error
```

En ese caso el organizador recibió la factura, pero el estado del pago no pudo actualizarse.

Este comportamiento debe ser tenido en cuenta si posteriormente se implementa un sistema de reintentos.

---

# 42. Resumen de la funcionalidad

La funcionalidad permite que un administrador envíe una factura de un `PagoEvento` al organizador correspondiente sin almacenar el archivo localmente.

El flujo principal es:

```text
ADMINISTRADOR
     |
     | Adjunta factura
     v
FACTURACIONCONTROLLER
     |
     | Valida archivo
     v
ENVIARFACTURASERVICE
     |
     +--> Busca PagoEvento
     |
     +--> Obtiene Evento
     |
     +--> Obtiene Usuario / Organizador
     |
     +--> Obtiene email
     |
     +--> Construye email HTML
     |
     v
IEMAILSERVICE
     |
     | Email + factura adjunta
     v
ORGANIZADOR
     |
     v
MODIFICARPAGOEVENTO
     |
     v
RESULTADOOPERACION
     |
     v
FACTURACIONCONTROLLER
     |
     +--> TempData["Exito"]
     |
     +--> Redirect -> PagoEvento/Get
```

La implementación queda preparada para extender el mismo patrón al envío de facturas correspondientes a `PagoAuspiciante`.
