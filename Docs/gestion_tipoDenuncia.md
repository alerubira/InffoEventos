# Gestión de Tipos de Denuncia

## Descripción

Se incorporó la funcionalidad de gestión de tipos de denuncia dentro del sistema. Esta característica permite administrar las categorías o clasificaciones que podrán utilizarse posteriormente para la creacion y visualizacion de Denuncias de un  evento.

La implementación sigue la arquitectura de capas utilizada en el proyecto, incluyendo controlador, servicios, repositorios, modelos y vistas específicas.

---

## Objetivos

* Centralizar la administración de tipos de denuncia.
* Facilitar la clasificación de denuncias.
* Mantener una estructura escalable para futuras funcionalidades relacionadas con denuncias.
* Aplicar la separación de responsabilidades mediante capas de presentación, negocio y acceso a datos.

---

## Componentes Incorporados

### Controlador

**TipoDenunciaController**

Responsable de gestionar las solicitudes relacionadas con los tipos de denuncia y coordinar la interacción entre las vistas y la capa de servicios.

---

### Modelo

**TipoDenuncia**

Entidad que representa un tipo de denuncia dentro del sistema.

Funciones principales:

* Identificación única.
* Almacenamiento de información descriptiva.
* Relación con futuras denuncias que utilicen dicho tipo.

---

### Repositorio

**ITipoDenunciaRepository**

Define las operaciones disponibles para el acceso a datos de tipos de denuncia.

**TipoDenunciaRepository**

Implementación concreta encargada de:

* Obtener registros.
* Crear registros.
* Actualizar registros.
* Eliminar registros.
* Buscar si existe el nombre
* Buscar si existe el nombre con id diferente

---

### Servicios

**ITipoDenunciaService**

Define las reglas de negocio disponibles para la gestión de tipos de denuncia.

**TipoDenunciaService**

Implementa la lógica de negocio necesaria para:

* Validar operaciones.
* Coordinar acciones con el repositorio.
* Aplicar reglas del sistema antes de persistir cambios.

---

### Vistas

Se incorporó el directorio:

```text
Views/TipoDenuncia/
```

Contiene las vistas necesarias para la administración de tipos de denuncia.

Funcionalidades disponibles:

* Listado de tipos de denuncia.
* Creación de nuevos tipos.
* Edición de tipos existentes.
* Eliminación de registros.

---

## Arquitectura Aplicada

```text
Usuario
   │
   ▼
TipoDenunciaController
   │
   ▼
ITipoDenunciaService
   │
   ▼
TipoDenunciaService
   │
   ▼
ITipoDenunciaRepository
   │
   ▼
TipoDenunciaRepository
   │
   ▼
Base de Datos
```

---

## Beneficios

* Mayor organización de las denuncias del sistema.
* Reutilización de categorías estandarizadas.
* Código desacoplado y mantenible.
* Facilidad para futuras ampliaciones relacionadas con denuncias.

---

## Consideraciones Futuras

* Asociación de denuncias con un tipo de evento obligatorio.
* Restricciones para evitar la eliminación de tipos en uso.
* Búsqueda y filtrado por tipo de denuncia.
* Auditoría de altas, modificaciones y eliminaciones.
* Gestión de estados (Activo/Inactivo).
