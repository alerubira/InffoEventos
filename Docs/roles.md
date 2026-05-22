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

Ejemplo:

```csharp id="rl3c1f"
if (usuario.Rol == "Administrador")
{
    return View("AdminPanel");
}
else
{
    return RedirectToAction("Index", "Home");
}