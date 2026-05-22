# Seguridad del Sistema

## 📌 Descripción

Este documento describe las medidas de seguridad implementadas en InffoEventos para proteger usuarios, sesiones y datos sensibles.

---

## 🔐 Autenticación

- Registro de usuarios con validación de datos.
- Inicio de sesión con verificación de credenciales.
- Contraseñas almacenadas de forma encriptada (hash).

---

## 🔑 Contraseñas

- Nunca se almacenan en texto plano.
- Se utiliza un servicio de hashing para protegerlas.

---

## 📧 Recuperación de contraseña

- Se genera un token único por solicitud.
- El token tiene tiempo de expiración.
- Se envía por correo electrónico al usuario.

---

## 👥 Control de acceso

- Sistema basado en roles (Usuario / Administrador).
- Validación de permisos en Controllers.
- Protección de rutas sensibles.

---

## 🧠 Sesiones

- El sistema mantiene sesión activa para usuarios autenticados.
- Se invalida la sesión al hacer logout.

---

## ⚠️ Recomendaciones

- No exponer información sensible en respuestas HTTP.
- Usar HTTPS en producción.
- Mantener dependencias actualizadas.