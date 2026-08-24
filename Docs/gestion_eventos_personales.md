# Gestión de Eventos Personales

## Descripción

Se incorpora la funcionalidad **"Mis Eventos"**, permitiendo que los organizadores visualicen y administren exclusivamente los eventos que han creado.

La funcionalidad obtiene automáticamente el usuario autenticado y muestra un listado personalizado de sus eventos, facilitando su gestión y administración.

---

# Objetivos

* Permitir a cada organizador consultar sus propios eventos.
* Mantener aislada la información entre organizadores.
* Facilitar la administración de eventos mediante una vista dedicada.
* Preparar la plataforma para futuras funcionalidades de publicación y gestión de eventos.

---

# Componentes Implementados

## Controlador

### Acción IndexPersonal

```csharp
[HttpGet]
public async Task<IActionResult> IndexPersonal()
```

### Responsabilidades

* Solicitar al servicio los eventos del organizador autenticado.
* Gestionar posibles errores de autorización o consulta.
* Mostrar la vista con los eventos obtenidos.

### Flujo

1. El usuario accede a "Mis Eventos".
2. El controlador solicita los eventos al servicio.
3. Si ocurre un error:

   * Se almacena el mensaje en TempData.
   * Se redirige al listado general.
4. Si la operación es exitosa:

   * Se renderiza la vista con los eventos obtenidos.

---

## Servicio de Eventos

### Método

```csharp
Task<ResultadoOperacion<List<Evento>>> ObtenerEventosPorOrganizador()
```

### Responsabilidades

* Obtener el identificador del usuario autenticado.
* Validar que exista una sesión válida.
* Solicitar los eventos al repositorio.
* Devolver una respuesta estandarizada mediante ResultadoOperacion.

### Validaciones

#### Usuario autenticado

Si no existe un usuario autenticado:

```csharp
return ResultadoOperacion<List<Evento>>
    .Fail(MensajesSistema.NoAutorizado);
```

---

## Repositorio

### Método

```csharp
ObtenerPorOrganizador(int idOrganizador)
```

### Funcionalidad

Recupera todos los eventos cuyo propietario coincide con el usuario autenticado.

### Consulta

```csharp
_context.Evento
    .Where(e => e.idUsuario == idOrganizador)
    .ToListAsync();
```

---

# Vista IndexPersonal

## Archivo

```text
Views/Evento/IndexPersonal.cshtml
```

## Modelo

```csharp
IEnumerable<Evento>
```

## Información mostrada

La vista presenta una tabla con:

| Campo  | Descripción              |
| ------ | ------------------------ |
| ID     | Identificador del evento |
| Título | Nombre del evento        |
| Fecha  | Fecha programada         |
| Estado | Estado actual del evento |

---

# Acciones Disponibles

## Vista previa

Permite visualizar cómo se mostrará el evento.

```html
<i class="fa-solid fa-eye"></i>
```

---

## Editar

Permite modificar los datos del evento.

```html
<i class="fa-solid fa-pen"></i>
```

---

## Eliminar

Permite eliminar el evento.

```html
<i class="fa-solid fa-trash-can"></i>
```

---

# Seguridad

La consulta de eventos se realiza utilizando el identificador del usuario autenticado obtenido mediante:

```csharp
IUsuarioActualService
```

Esto garantiza que cada organizador solo pueda acceder a los eventos asociados a su cuenta.

---

# Navegación

Se agregó acceso a la sección:

```text
Mis Eventos
```

desde la barra de navegación principal.

---

# Beneficios

* Mejor organización de eventos por usuario.
* Mayor seguridad en el acceso a la información.
* Experiencia de administración más clara para organizadores.
* Base preparada para futuras funcionalidades de publicación, aprobación y monetización de eventos.

---

# Archivos Modificados

```text
Controllers/EventoController.cs
Services/Interfaces/IEventoService.cs
Services/EventoService.cs
Repositories/Interfaces/IEventoRepository.cs
Repositories/EventoRepository.cs
Views/Evento/IndexPersonal.cshtml
Views/Evento/Index.cshtml
Views/Shared/_NavBar.cshtml
Program.cs
Constants/MensajesSistema.cs
Models/Evento.cs
```
## Generación de enlaces públicos

La generación de enlaces públicos de los eventos se encuentra centralizada mediante `IEventoUrlService`.

Esto evita que los controladores y servicios construyan manualmente la URL del evento.

### 1. Definición de la ruta pública

La ruta pública se define en `EventoController` mediante una ruta con nombre:

```csharp
[AllowAnonymous]
[HttpGet("/" + Rutas.RUTA_EVENTOS + "/{slug}", Name = "EventoPublico")]
public async Task<IActionResult> Ver(string slug)
{
    var resultado = await _eventoService.ObtenerEventoPublico(slug);

    if (!resultado.Exito)
    {
        return NotFound();
    }

    return View(resultado.Datos);
}