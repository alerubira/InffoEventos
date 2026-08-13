# EmailService

## 1. Descripción

`EmailService` es el servicio encargado de realizar el envío de correos electrónicos desde la aplicación **InffoEventos**.

Implementa la interfaz `IEmailService` y utiliza el protocolo **SMTP** para realizar los envíos.

El servicio permite:

* Enviar correos electrónicos sin archivos adjuntos.
* Enviar correos electrónicos con un archivo adjunto en formato PDF.
* Configurar los parámetros del servidor SMTP mediante `EmailSettings`.

---

## 2. Ubicación

```text
Services/
├── EmailService.cs
└── Interfaces/
    └── IEmailService.cs
```

La implementación se encuentra en:

```text
Services/EmailService.cs
```

La interfaz se encuentra en:

```text
Services/Interfaces/IEmailService.cs
```

---

## 3. Interfaz `IEmailService`

La interfaz define las operaciones disponibles para el envío de correos:

```csharp
public interface IEmailService
{
    Task EnviarEmailAsync(
        string destinatario,
        string asunto,
        string cuerpo);

    Task EnviarEmailConAdjuntoAsync(
        string destinatario,
        string asunto,
        string cuerpo,
        byte[] archivo,
        string nombreArchivo);
}
```

La utilización de una interfaz permite que otros servicios dependan de la abstracción `IEmailService` y no directamente de la implementación `EmailService`.

---

## 4. Dependencias

`EmailService` utiliza las siguientes clases y componentes:

### `System.Net`

Se utiliza para `NetworkCredential`, que permite proporcionar las credenciales necesarias para conectarse al servidor SMTP.

### `System.Net.Mail`

Proporciona las clases utilizadas para crear y enviar los correos:

* `SmtpClient`
* `MailMessage`
* `Attachment`

### `Microsoft.Extensions.Options`

Se utiliza `IOptions<T>` para obtener la configuración de correo desde la configuración de la aplicación.

### `EmailSettings`

Contiene los parámetros necesarios para establecer la conexión con el servidor SMTP.

El servicio recibe esta configuración mediante inyección de dependencias:

```csharp
public EmailService(IOptions<EmailSettings> settings)
{
    _settings = settings.Value;
}
```

---

## 5. Configuración SMTP

La conexión SMTP utiliza los valores definidos en `EmailSettings`.

Los datos utilizados por `EmailService` son:

| Propiedad     | Descripción                                   |
| ------------- | --------------------------------------------- |
| `SmtpServer`  | Dirección del servidor SMTP                   |
| `Port`        | Puerto utilizado por el servidor SMTP         |
| `FromAddress` | Dirección desde la cual se envían los correos |
| `Password`    | Credencial utilizada para autenticarse        |
| `DisplayName` | Nombre mostrado como remitente                |

La conexión se configura de la siguiente manera:

```csharp
using var smtpClient = new SmtpClient(_settings.SmtpServer)
{
    Port = _settings.Port,
    Credentials = new NetworkCredential(
        _settings.FromAddress,
        _settings.Password
    ),
    EnableSsl = true
};
```

La conexión utiliza SSL mediante:

```csharp
EnableSsl = true
```

### Seguridad

Las credenciales SMTP no deben almacenarse directamente en el código fuente.

Deben mantenerse en la configuración segura correspondiente al entorno de ejecución, utilizando mecanismos apropiados para proteger la contraseña.

---

# 6. Métodos

## 6.1 `EnviarEmailAsync`

### Descripción

Envía un correo electrónico sin archivos adjuntos.

### Firma

```csharp
Task EnviarEmailAsync(
    string destinatario,
    string asunto,
    string cuerpo);
```

### Parámetros

| Parámetro      | Tipo     | Descripción                          |
| -------------- | -------- | ------------------------------------ |
| `destinatario` | `string` | Dirección de correo del destinatario |
| `asunto`       | `string` | Asunto del correo                    |
| `cuerpo`       | `string` | Contenido del correo                 |

El cuerpo del correo se configura como HTML mediante:

```csharp
IsBodyHtml = true
```

### Ejemplo de utilización

```csharp
await _emailService.EnviarEmailAsync(
    destinatario,
    "Confirmación de registro",
    "<h1>Bienvenido</h1><p>Su registro fue realizado correctamente.</p>"
);
```

---

## 6.2 `EnviarEmailConAdjuntoAsync`

### Descripción

Envía un correo electrónico con un archivo adjunto.

Actualmente el método está preparado para adjuntar archivos PDF.

### Firma

```csharp
Task EnviarEmailConAdjuntoAsync(
    string destinatario,
    string asunto,
    string cuerpo,
    byte[] archivo,
    string nombreArchivo);
```

### Parámetros

| Parámetro       | Tipo     | Descripción                          |
| --------------- | -------- | ------------------------------------ |
| `destinatario`  | `string` | Dirección de correo del destinatario |
| `asunto`        | `string` | Asunto del correo                    |
| `cuerpo`        | `string` | Contenido HTML del correo            |
| `archivo`       | `byte[]` | Contenido binario del archivo        |
| `nombreArchivo` | `string` | Nombre que tendrá el archivo adjunto |

El archivo se recibe directamente como un arreglo de bytes, por lo que no es necesario que exista previamente como archivo físico en el servidor.

### Creación del adjunto

El contenido recibido se convierte en un `MemoryStream`:

```csharp
using var stream = new MemoryStream(archivo);
```

Posteriormente se crea el adjunto:

```csharp
var attachment = new Attachment(
    stream,
    nombreArchivo,
    "application/pdf"
);
```

El tipo MIME utilizado es:

```text
application/pdf
```

Finalmente, el adjunto se incorpora al mensaje:

```csharp
mailMessage.Attachments.Add(attachment);
```

### Ejemplo de utilización

```csharp
await _emailService.EnviarEmailConAdjuntoAsync(
    destinatario,
    "Factura del evento",
    "<p>Adjuntamos la factura correspondiente al pago.</p>",
    archivo,
    "Factura_123.pdf"
);
```

---

# 7. Manejo del resultado del envío

Los métodos del servicio no devuelven un `ResultadoOperacion`.

Su firma utiliza:

```csharp
Task
```

Por lo tanto, cuando el envío se completa correctamente, el método finaliza normalmente.

Cuando ocurre un error durante el envío, `SendMailAsync` puede lanzar una excepción.

Ejemplo:

```csharp
await smtpClient.SendMailAsync(mailMessage);
```

Los servicios que utilizan `EmailService` pueden capturar la excepción y convertirla en el resultado correspondiente para la lógica de negocio.

Por ejemplo:

```csharp
try
{
    await _emailService.EnviarEmailConAdjuntoAsync(
        destinatario,
        asunto,
        cuerpo,
        archivo,
        nombreArchivo);
}
catch (Exception)
{
    return ResultadoOperacion.Fail(
        "No se pudo enviar la factura por correo electrónico.");
}
```

Esto permite que la lógica de negocio determine qué hacer cuando el servidor SMTP no acepta el mensaje.

---

# 8. Flujo de envío

## Correo simple

```text
Servicio consumidor
        │
        ▼
IEmailService
        │
        ▼
EmailService
        │
        ▼
Configuración SMTP
        │
        ▼
SmtpClient
        │
        ▼
Servidor SMTP
        │
        ▼
Destinatario
```

## Correo con adjunto

```text
Servicio consumidor
        │
        ├── destinatario
        ├── asunto
        ├── cuerpo
        ├── archivo
        └── nombreArchivo
                │
                ▼
        EmailService
                │
                ▼
          MemoryStream
                │
                ▼
            Attachment
                │
                ▼
          MailMessage
                │
                ▼
           SmtpClient
                │
                ▼
          Servidor SMTP
                │
                ▼
            Destinatario
```

---

# 9. Uso en el flujo de facturación

`EmailService` es utilizado por el servicio encargado del envío de facturas de `PagoEvento`.

El flujo general es:

```text
PagoEvento
    │
    ▼
EnviarFacturaService
    │
    ├── obtiene el pago
    ├── obtiene el organizador
    ├── valida el archivo
    ├── construye el correo
    │
    ▼
IEmailService
    │
    ▼
EnviarEmailConAdjuntoAsync
    │
    ▼
Servidor SMTP
    │
    ▼
Organizador
```

Una vez que el envío del correo se completa correctamente, el flujo de facturación puede continuar con la actualización del estado del `PagoEvento`.

---

# 10. Liberación de recursos

El servicio utiliza `using` para liberar correctamente los recursos utilizados durante el envío.

Se liberan:

* `SmtpClient`
* `MailMessage`
* `MemoryStream`

En el caso del correo con adjunto, también se gestiona el ciclo de vida del `Attachment` mediante los recursos asociados al `MailMessage`.

Esto evita mantener conexiones, streams u objetos de correo abiertos innecesariamente.

---

# 11. Consideraciones

* Los correos se envían utilizando SMTP.
* Los cuerpos de los mensajes se interpretan como HTML.
* Los adjuntos de facturación se manejan actualmente como PDF.
* El archivo adjunto se recibe como `byte[]`.
* El servicio no almacena archivos en disco.
* Las credenciales SMTP deben mantenerse fuera del código fuente.
* Los servicios consumidores son responsables de manejar las excepciones producidas durante el envío.
* Un envío exitoso significa que `SendMailAsync` completó correctamente; esto no garantiza que el destinatario haya leído el correo ni que no haya sido filtrado como spam.

---

# 12. Responsabilidad del servicio

`EmailService` debe mantenerse enfocado exclusivamente en la **infraestructura de envío de correo electrónico**.

La lógica de negocio, como:

* decidir cuándo enviar una factura,
* validar el `PagoEvento`,
* determinar el destinatario,
* construir el contenido específico del correo,
* actualizar `facturaEntregada`,

corresponde a los servicios de negocio que utilizan `IEmailService`.

Esto mantiene una separación clara entre la infraestructura de comunicación y la lógica propia de InffoEventos.
