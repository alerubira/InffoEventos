# Sistema de Autenticación

## Funcionalidades implementadas

- Registro de usuarios
- Inicio de sesión
- Cierre de sesión
- Recuperación de contraseña
- Verificación de email

---

## Arquitectura utilizada

El sistema utiliza:

- Controllers
- Services
- Repositories
- ViewModels

---

## Flujo de Login

1. El usuario ingresa email y contraseña.
2. El sistema valida credenciales.
3. Se genera sesión autenticada.
4. Se redirige al sistema.

---

## Recuperación de contraseña

1. El usuario solicita recuperación.
2. Se genera token temporal.
3. Se envía email.
4. El usuario accede al enlace.
5. Puede establecer nueva contraseña.

---

## Seguridad

- Contraseñas hasheadas.
- Tokens temporales.
- Validaciones de formularios.
- Protección de rutas autenticadas.
# Centralización de Requerimientos de Contraseña

## Descripción

Se centralizaron los requisitos de validación de contraseñas mediante una clase de constantes compartidas.

El objetivo es evitar la duplicación de valores y mensajes de validación en distintos ViewModels del sistema.

---

# Problema anterior

Las reglas de contraseña se encontraban repetidas en múltiples ViewModels:

* LoginVM
* RegisterVM
* ResetPasswordVM
* UsuarioEditarPasswordVM

Esto generaba varios inconvenientes:

* Duplicación de código.
* Mayor riesgo de inconsistencias.
* Necesidad de modificar múltiples archivos ante un cambio de política.
* Mayor dificultad de mantenimiento.

---

# Solución implementada

Se creó la clase:

```text
Constants/RequerimientosClaves.cs
```

La misma concentra los valores utilizados por las validaciones de contraseña.

Ejemplo:

```csharp
public static class RequerimientosClaves
{
    public const int LongitudMinima = 8;

    public const int LongitudMaxima = 100;

    public const string MensajeLongitud =
        "La contraseña debe tener al menos 8 caracteres.";
}
```

---

# ViewModels actualizados

Se reemplazaron valores hardcodeados por referencias a constantes compartidas en:

## LoginVM

Validaciones relacionadas con autenticación.

---

## RegisterVM

Validaciones utilizadas durante el registro de usuarios.

---

## ResetPasswordVM

Validaciones utilizadas durante el restablecimiento de contraseña.

---

## UsuarioEditarPasswordVM

Validaciones utilizadas durante el cambio de contraseña desde el perfil del usuario.

---

# Beneficios obtenidos

## Consistencia

Todas las pantallas utilizan exactamente las mismas reglas de validación.

---

## Mantenimiento simplificado

Si la política de contraseñas cambia, la modificación se realiza en un único lugar.

Ejemplo:

```text
8 caracteres → 12 caracteres
```

Solo requiere modificar la constante correspondiente.

---

## Reducción de duplicación

Se eliminan valores repetidos distribuidos en múltiples ViewModels.

---

## Escalabilidad

Permite incorporar nuevas reglas de seguridad sin afectar la estructura existente.

Por ejemplo:

* Longitud mínima.
* Longitud máxima.
* Complejidad de contraseña.
* Expresiones regulares.
* Mensajes reutilizables.

---

# Buenas prácticas aplicadas

* Principio DRY (Don't Repeat Yourself).
* Centralización de configuraciones compartidas.
* Reutilización de constantes.
* Mejora de mantenibilidad.
* Mayor consistencia entre módulos de autenticación y gestión de usuarios.
