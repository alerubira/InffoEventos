# UsuarioActualService

## Objetivo

Centralizar el acceso a la información del usuario autenticado para evitar la repetición de código en controladores y servicios.

Antes de esta implementación, cada controlador obtenía el identificador del usuario autenticado leyendo directamente las claims del token.

Ejemplo:

```csharp
string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

if (string.IsNullOrEmpty(idClaim))
{
    return RedirectToAction("Login", "Auth");
}

int idUsuario = int.Parse(idClaim);
```

Este patrón se repetía en múltiples acciones y generaba acoplamiento con la infraestructura de autenticación.

---

# Solución Implementada

Se incorporó un servicio encargado de exponer la información del usuario autenticado.

## Interfaz

Archivo:

```text
Services/Interfaces/IUsuarioActualService.cs
```

Responsabilidad:

* Obtener información del usuario autenticado.
* Centralizar el acceso a claims.
* Evitar duplicación de lógica.

---

# Implementación

Archivo:

```text
Services/UsuarioActualService.cs
```

El servicio utiliza:

```csharp
IHttpContextAccessor
```

para acceder al contexto HTTP actual y recuperar las claims del usuario autenticado.

Información disponible actualmente:

* IdUsuario

Información que podrá agregarse posteriormente:

* Email
* Nombre completo
* Rol
* Organización
* Permisos específicos

---

# Registro en Inyección de Dependencias

Se registró en Program.cs:

```csharp
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
    IUsuarioActualService,
    UsuarioActualService>();
```

De esta forma el servicio puede ser utilizado desde cualquier controlador o servicio de la aplicación.

---

# Uso en Servicios

Ejemplo:

```csharp
public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioActualService _usuarioActual;

    public UsuarioService(
        IUsuarioActualService usuarioActual)
    {
        _usuarioActual = usuarioActual;
    }
}
```

Obtención del usuario autenticado:

```csharp
int? idUsuario = _usuarioActual.IdUsuario;
```

---

# Beneficios

## Menor duplicación

Se elimina la necesidad de repetir:

```csharp
User.FindFirst(...)
```

en múltiples controladores.

---

## Mayor mantenibilidad

Si cambia la forma de almacenar las claims, la modificación se realiza en un único lugar.

Antes:

```text
UsuarioController
EventoController
PublicidadController
OrganizacionController
NotificacionController
```

Todos requerían modificaciones.

Ahora:

```text
UsuarioActualService
```

es el único punto de mantenimiento.

---

## Menor acoplamiento

Los servicios dejan de depender directamente de:

```csharp
ClaimsPrincipal
```

o

```csharp
HttpContext
```

---

## Escalabilidad

La solución está preparada para futuras funcionalidades:

* Eventos
* Organizaciones
* Publicidades
* Comentarios
* Favoritos
* Notificaciones
* Auditoría

---

# Casos de Uso Recomendados

Utilizar UsuarioActualService para operaciones relacionadas con el usuario autenticado:

```text
ActualizarLogo
ActualizarBanner
EditarMiPerfil
CambiarPassword
CrearEvento
CrearPublicidad
CrearComentario
```

---

# Casos donde NO debe utilizarse

Cuando la operación actúa sobre una entidad cuyo identificador es recibido explícitamente.

Ejemplos:

```text
ObtenerUsuario(id)
EditarUsuario(id)
EliminarUsuario(id)
EditarEvento(id)
EliminarEvento(id)
```

En estos casos el identificador debe continuar llegando como parámetro.

---

# Estado Actual

Implementado:

* Obtención centralizada del usuario autenticado.
* Integración mediante Dependency Injection.
* Utilización en UsuarioService.

Pendiente:

* Incorporar Email.
* Incorporar Rol.
* Incorporar Nombre Completo.
* Incorporar información de Organización.
* Soporte para permisos avanzados y auditoría.
