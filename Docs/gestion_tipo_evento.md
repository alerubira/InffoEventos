# Gestión de Tipos de Evento

## Descripción

Se incorporó la funcionalidad de gestión de tipos de evento dentro del sistema. Esta característica permite administrar las categorías o clasificaciones que podrán utilizarse posteriormente en la creación y organización de eventos.

La implementación sigue la arquitectura de capas utilizada en el proyecto, incluyendo controlador, servicios, repositorios, modelos y vistas específicas.

---

## Objetivos

* Centralizar la administración de tipos de evento.
* Facilitar la clasificación de eventos.
* Mantener una estructura escalable para futuras funcionalidades relacionadas con eventos.
* Aplicar la separación de responsabilidades mediante capas de presentación, negocio y acceso a datos.

---

## Componentes Incorporados

### Controlador

**TipoEventoController**

Responsable de gestionar las solicitudes relacionadas con los tipos de evento y coordinar la interacción entre las vistas y la capa de servicios.

---

### Modelo

**TipoEvento**

Entidad que representa un tipo de evento dentro del sistema.

Funciones principales:

* Identificación única.
* Almacenamiento de información descriptiva.
* Relación con futuros eventos que utilicen dicho tipo.

---

### Repositorio

**ITipoEventoRepository**

Define las operaciones disponibles para el acceso a datos de tipos de evento.

**TipoEventoRepository**

Implementación concreta encargada de:

* Obtener registros.
* Crear registros.
* Actualizar registros.
* Eliminar registros.

---

### Servicios

**ITipoEventoService**

Define las reglas de negocio disponibles para la gestión de tipos de evento.

**TipoEventoService**

Implementa la lógica de negocio necesaria para:

* Validar operaciones.
* Coordinar acciones con el repositorio.
* Aplicar reglas del sistema antes de persistir cambios.

---

### Vistas

Se incorporó el directorio:

```text
Views/TipoEvento/
```

Contiene las vistas necesarias para la administración de tipos de evento.

Funcionalidades disponibles:

* Listado de tipos de evento.
* Creación de nuevos tipos.
* Edición de tipos existentes.
* Eliminación de registros.

---

## Arquitectura Aplicada

```text
Usuario
   │
   ▼
TipoEventoController
   │
   ▼
ITipoEventoService
   │
   ▼
TipoEventoService
   │
   ▼
ITipoEventoRepository
   │
   ▼
TipoEventoRepository
   │
   ▼
Base de Datos
```

---

## Beneficios

* Mayor organización de los eventos del sistema.
* Reutilización de categorías estandarizadas.
* Código desacoplado y mantenible.
* Facilidad para futuras ampliaciones relacionadas con eventos.

---

## Consideraciones Futuras

* Asociación de eventos con un tipo de evento obligatorio.
* Restricciones para evitar la eliminación de tipos en uso.
* Búsqueda y filtrado por tipo de evento.
* Auditoría de altas, modificaciones y eliminaciones.
* Gestión de estados (Activo/Inactivo).
