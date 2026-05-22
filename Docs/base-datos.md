# Base de Datos

## 📌 Descripción general

La base de datos del sistema InffoEventos está diseñada para gestionar usuarios, roles y eventos, permitiendo la interacción entre los distintos actores del sistema.

---

## 🗂️ Tablas principales

### 👤 Usuario
Tabla que almacena los datos de los usuarios registrados.

Campos principales:
- Id
- Nombre
- Email
- PasswordHash
- RolId
- Estado
- FechaRegistro

---

### 🔐 Rol
Define los permisos dentro del sistema.

Ejemplos:
- Administrador
- Usuario

Relación:
- Un rol puede tener muchos usuarios.

---

### 📅 Evento
Representa los eventos creados en la plataforma.

Campos posibles:
- Id
- Titulo
- Descripcion
- Fecha
- Ubicacion
- UsuarioId (creador)

---

## 🔗 Relaciones

- Usuario → Rol (Muchos a uno)
- Usuario → Evento (Uno a muchos)

---

## ⚙️ Consideraciones

- Se utilizan claves primarias autoincrementales.
- Se aplican claves foráneas para mantener integridad referencial.
- Se recomienda usar migraciones de Entity Framework Core.