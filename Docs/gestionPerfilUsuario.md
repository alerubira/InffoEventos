# Gestión de Perfil de Usuario

## Descripción

Se implementó el módulo de perfil de usuario autenticado, permitiendo visualizar y editar la información personal del usuario actualmente logueado.

La funcionalidad utiliza autenticación basada en claims y separación por capas (`Controller`, `Service`, `Repository`) siguiendo buenas prácticas de arquitectura en ASP.NET Core MVC.

---

# Funcionalidades implementadas

## Visualización de perfil

El usuario autenticado puede acceder a su perfil y visualizar:

* Nombre
* Apellido
* Email
* Teléfono
* Organización
* Rol
* Fecha de registro
* Foto de perfil
* Logo de organización

---

## Edición de perfil

Se agregó la posibilidad de editar:

* Nombre
* Apellido
* Email
* Teléfono
* Nombre de organización

---

# Seguridad implementada

## Validación mediante Claims

El ID del usuario autenticado se obtiene desde:

```csharp
ClaimTypes.NameIdentifier
```

Antes de editar un perfil se verifica que:

* El usuario autenticado coincida con el `IdUsuario` recibido.
* El usuario exista y esté activo.

---

## Validación de email único

Si el usuario modifica el email:

* Se verifica que el nuevo email no exista en otro usuario activo.
* Se reutiliza la validación existente del módulo de autenticación.

---

# Arquitectura utilizada

## Repository

Responsable únicamente del acceso a datos mediante Entity Framework Core.

### Métodos implementados

* `ObtenerUsuarioPorId`
* `GuardarCambios`

---

## Service

Responsable de:

* Validaciones
* Reglas de negocio
* Mapeo entre entidades y ViewModels

### Métodos implementados

* `ObtenerUsuarioPorId`
* `EditarUsuario`

---

## Controller

Responsable únicamente del manejo HTTP y redirecciones.

### Acciones implementadas

* `Detalle`
* `EditPerfil`

---

# ViewModels agregados

## UsuarioDetalleVM

Utilizado para mostrar información del perfil.

## UsuarioEditarVM

Utilizado para edición segura del perfil.

---

# Vistas agregadas

## Views/Usuario/Detalle.cshtml

Vista de perfil del usuario autenticado.

## Views/Usuario/EditPerfil.cshtml

Formulario de edición de perfil.

---

# Mejoras aplicadas

* Separación de responsabilidades
* Uso de ViewModels en lugar de entidades
* Prevención de modificación de campos sensibles
* Uso correcto del tracking de Entity Framework Core
* Implementación del patrón PRG (Post/Redirect/Get)
* Validaciones centralizadas en Services
