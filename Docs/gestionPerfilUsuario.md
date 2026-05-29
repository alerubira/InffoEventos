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
# Cambio de Contraseña de Usuario

## Descripción

Se implementó la funcionalidad para que un usuario autenticado pueda actualizar su contraseña desde su perfil.

La funcionalidad sigue la arquitectura de capas utilizada en el proyecto:

* Controller
* Service
* Repository
* ViewModel

---

# Flujo de funcionamiento

## Acceso a la pantalla

El usuario accede desde la vista de perfil mediante la opción:

```text
Cambiar Contraseña
```

La acción `EditPassword` obtiene el identificador del usuario desde las claims de autenticación y genera el ViewModel necesario para la vista.

---

## Formulario de cambio

El formulario solicita:

* Contraseña actual
* Nueva contraseña
* Confirmación de nueva contraseña

---

# ViewModel utilizado

## UsuarioEditarPasswordVM

Campos:

| Campo             | Descripción                         |
| ----------------- | ----------------------------------- |
| IdUsuario         | Identificador del usuario           |
| PasswordActual    | Contraseña actual                   |
| NuevaPassword     | Nueva contraseña                    |
| ConfirmarPassword | Confirmación de la nueva contraseña |

Validaciones implementadas:

* Todos los campos son obligatorios.
* La nueva contraseña debe tener al menos 8 caracteres.
* La confirmación debe coincidir con la nueva contraseña.

---

# Validaciones de seguridad

Antes de actualizar la contraseña se realizan las siguientes verificaciones:

## Usuario autenticado

Se obtiene el identificador desde:

```csharp
ClaimTypes.NameIdentifier
```

---

## Integridad de la solicitud

Se verifica que:

```text
IdUsuario del formulario
=
IdUsuario de la claim
```

Esto evita modificaciones maliciosas del formulario.

---

## Existencia del usuario

Se valida que el usuario exista y se encuentre activo.

---

## Contraseña actual

Se verifica que la contraseña ingresada coincida con la contraseña almacenada.

La comparación se realiza utilizando el servicio de hashing de contraseñas utilizado por el sistema.

---

## Nueva contraseña

La nueva contraseña es validada antes de almacenarse.

Posteriormente se genera un nuevo hash y se reemplaza el valor almacenado.

---

# Persistencia

La actualización se realiza mediante Entity Framework Core utilizando el mecanismo de tracking de entidades.

Una vez modificada la propiedad correspondiente se ejecuta:

```csharp
await _usuarioRepository.GuardarCambios();
```

---

# Experiencia de usuario

Se implementa el patrón:

```text
POST → Redirect → GET
```

Beneficios:

* Evita reenvío de formularios.
* Recarga información actualizada desde la base de datos.
* Mejora la experiencia del usuario.

---

# Beneficios de la implementación

* Validación de identidad mediante claims.
* Protección frente a manipulación de formularios.
* Reutilización del sistema de hashing existente.
* Separación de responsabilidades por capas.
* Uso de ViewModels específicos.
* Compatibilidad con futuras políticas de seguridad.

