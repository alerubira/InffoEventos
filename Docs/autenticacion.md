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