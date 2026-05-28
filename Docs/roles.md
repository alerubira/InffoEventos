# Roles del Sistema

## 📌 Descripción

El sistema InffoEventos utiliza roles para controlar el acceso a las distintas funcionalidades de la plataforma.

---

## 🔐 Roles definidos

### 👑 Administrador

Usuario con acceso completo al sistema.

#### Permisos:
- Crear, editar y eliminar eventos
- Administrar usuarios
- Asignar roles
- Acceder a panel de administración

---

### 👤 Usuario

Usuario estándar del sistema.

#### Permisos:
- Registrarse e iniciar sesión
- Ver eventos disponibles
- Participar en eventos (si aplica)
- Editar su perfil

---

## 🔗 Asignación de roles

- Los usuarios se asignan a un rol al momento del registro o por un administrador.
- El rol se guarda en la base de datos en la tabla `Usuario`.

---

## ⚙️ Implementación en el sistema

- Se utiliza autenticación basada en cookies o sesiones.
- Se valida el rol en los Controllers mediante filtros o lógica condicional.

# Gestión de Roles

## Descripción

Se implementó un módulo completo de gestión de roles para la aplicación **InffoEventos**, permitiendo administrar los distintos tipos de usuarios del sistema.

El módulo incluye:

* Listado de roles.
* Creación de roles.
* Edición de roles.
* Eliminación de roles.
* Validaciones de formulario.
* Protección mediante políticas de autorización.
* Integración visual en el sistema de navegación.

---

# Estructura Implementada

## Controlador

### `RolController`

Responsable de manejar las operaciones CRUD de roles.

### Acciones implementadas

| Acción   | Método | Descripción                         |
| -------- | ------ | ----------------------------------- |
| `Index`  | GET    | Lista todos los roles               |
| `Create` | GET    | Muestra formulario de creación      |
| `Create` | POST   | Guarda un nuevo rol                 |
| `Edit`   | GET    | Muestra formulario de edición       |
| `Edit`   | POST   | Actualiza un rol                    |
| `Delete` | GET    | Muestra confirmación de eliminación |
| `Delete` | POST   | Elimina un rol                      |

---

# Modelo

## `Rol`

Representa un rol del sistema.

### Propiedades

| Propiedad | Tipo   | Descripción           |
| --------- | ------ | --------------------- |
| `idRol`   | int    | Identificador del rol |
| `nombre`  | string | Nombre del rol        |

### Validaciones

```csharp
[Required(ErrorMessage = "El nombre del rol es obligatorio.")]
[StringLength(50)]
```

---

# Repositorio

## `IRolRepository`

Define las operaciones de acceso a datos relacionadas con roles.

## `RolRepository`

Implementa la lógica de acceso a datos utilizando MySQL.

Funciones principales:

* Obtener todos los roles.
* Obtener rol por ID.
* Crear rol.
* Editar rol.
* Eliminar rol.

---

# Servicios

## `IRolService`

Define la lógica de negocio para la gestión de roles.

## `RolService`

Contiene validaciones y coordinación entre controlador y repositorio.

---

# Seguridad

## Política de autorización

Se agregó una política para permitir acceso únicamente a administradores.

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrador", policy =>
        policy.RequireClaim(ClaimTypes.Role, "1"));
});
```

## Uso en controladores

```csharp
[Authorize(Policy = "Administrador")]
```

---

# Claims JWT

El rol se almacena utilizando:

```csharp
new Claim(ClaimTypes.Role, usuario.idRol.ToString())
```

Esto permite validar permisos utilizando:

```csharp
User.IsInRole("1")
```

o:

```csharp
User.Claims.Any(c => c.Type == ClaimTypes.Role)
```

---

# Vistas

## Vistas implementadas

| Vista           | Descripción                 |
| --------------- | --------------------------- |
| `Index.cshtml`  | Lista de roles              |
| `Create.cshtml` | Alta y edición              |
| `Delete.cshtml` | Confirmación de eliminación |

---

# Interfaz de Usuario

Se utilizó Bootstrap para:

* Formularios responsivos.
* Alertas visuales.
* Confirmaciones de eliminación.
* Centrados y distribución de componentes.

---

# Navegación

Se agregó acceso al módulo desde:

* `_Layout.cshtml`
* `_NavBar.cshtml`

---

# Mensajes del Sistema

Se agregaron constantes en:

```text
Constants/MensajesSistema.cs
```

para centralizar mensajes reutilizables.

---

# Objetivo del módulo

Centralizar la administración de permisos y tipos de usuario dentro del sistema, facilitando el control de acceso y escalabilidad futura.
