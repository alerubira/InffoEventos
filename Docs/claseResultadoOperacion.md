# Clase ResultadoOperacion

## Descripción

La aplicación utiliza las clases `ResultadoOperacion` y `ResultadoOperacion<T>` para estandarizar las respuestas entre las capas `Service`, `Controller` y otras partes del sistema.

Este enfoque permite:

* Centralizar respuestas exitosas y errores.
* Evitar el uso excesivo de excepciones para validaciones de negocio.
* Mantener una estructura consistente en toda la aplicación.
* Facilitar el manejo de mensajes hacia la interfaz de usuario.

---

# ResultadoOperacion

Representa una operación sin retorno de datos.

## Propiedades

| Propiedad | Tipo    | Descripción                        |
| --------- | ------- | ---------------------------------- |
| Exito     | bool    | Indica si la operación fue exitosa |
| Mensaje   | string? | Mensaje descriptivo del resultado  |

## Métodos estáticos

### Ok()

Genera una respuesta exitosa.

```csharp
ResultadoOperacion.Ok();
ResultadoOperacion.Ok("Perfil actualizado correctamente.");
```

### Fail()

Genera una respuesta fallida.

```csharp
ResultadoOperacion.Fail("El usuario no existe.");
```

---

# ResultadoOperacion<T>

Representa una operación que devuelve datos.

## Propiedades

| Propiedad | Tipo | Descripción                            |
| --------- | ---- | -------------------------------------- |
| Datos     | T    | Información retornada por la operación |

Hereda además:

* `Exito`
* `Mensaje`

---

# Ejemplos de uso

## Service

```csharp
return ResultadoOperacion.Ok(
    "Usuario actualizado correctamente.");
```

## Service con retorno de datos

```csharp
return ResultadoOperacion<UsuarioDetalleVM>
    .Ok(usuarioVM);
```

## Error de validación

```csharp
return ResultadoOperacion.Fail(
    "El email ya existe.");
```

---

# Beneficios del enfoque

* Código más limpio y predecible.
* Menor acoplamiento entre capas.
* Mejor control de errores de negocio.
* Facilita validaciones en Controllers.
* Compatible con futuras APIs REST.
