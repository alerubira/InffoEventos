# Gestión de Auspiciantes de Eventos

## Descripción

Se incorpora el módulo **Auspiciante** para permitir asociar patrocinadores, colaboradores o instituciones a un evento.

Los auspiciantes pueden administrarse desde el panel del organizador y visualizarse en la vista previa del evento, mostrando la información que posteriormente verá el público.

---

## Objetivo

Permitir que los organizadores destaquen empresas, instituciones o personas que colaboran con la realización de un evento, centralizando su administración en un único módulo.

---

## Estructura de Datos

### Tabla: `auspiciante`

| Campo | Tipo | Descripción |
| ------ | ---- | ----------- |
| id_auspiciante | int | Identificador único |
| id_evento | int | Evento asociado |
| nombre | varchar(150) | Nombre del auspiciante |
| datos_complementarios | varchar(150) | Información adicional |
| imagen | varchar(150) | Ruta de la imagen |

---

## Relaciones

### Evento → Auspiciantes

Un evento puede tener múltiples auspiciantes.

```text
Evento
 ├── Auspiciante 1
 ├── Auspiciante 2
 └── Auspiciante N
```

### Navegación en Entidades

Evento

```csharp
public ICollection<Auspiciante> Auspiciantes { get; set; }
```

Auspiciante

```csharp
public Evento? Evento { get; set; }
```

---

## Gestión

El módulo permite administrar completamente los auspiciantes asociados a un evento.

Las operaciones disponibles son:

- Crear.
- Editar.
- Eliminar.
- Consultar.

Todas las operaciones validan que el usuario autenticado sea propietario del evento correspondiente.

---

## Creación

Durante la creación del auspiciante el organizador puede registrar:

- Nombre.
- Datos complementarios.
- Imagen.

La imagen es procesada automáticamente antes de almacenarse para mantener un tamaño uniforme y optimizar su almacenamiento.

---

## Edición

Permite modificar cualquiera de los datos registrados.

Cuando el organizador reemplaza la imagen del auspiciante:

1. Se guarda la nueva imagen.
2. Se actualiza el registro en la base de datos.
3. Se elimina la imagen anterior del servidor.

---

## Eliminación

La eliminación se realiza directamente desde la pantalla de edición mediante una confirmación previa.

Al confirmar:

1. Se elimina el registro de la base de datos.
2. Se intenta eliminar la imagen física asociada.

La eliminación de la imagen se realiza después de confirmar correctamente los cambios en la base de datos para evitar inconsistencias.

---

## Vista Previa

Los auspiciantes forman parte de la vista previa del evento.

Cada auspiciante muestra:

- Imagen.
- Nombre.
- Datos complementarios.

Cuando un evento no posee auspiciantes registrados, la vista previa informa dicha situación.

---

## Imágenes

Las imágenes son administradas mediante el helper de imágenes del proyecto.

Las operaciones soportadas son:

- Procesamiento.
- Redimensionamiento.
- Compresión.
- Eliminación.
- Imagen predeterminada cuando corresponde.

---

## Seguridad

Todas las operaciones verifican que el usuario tenga permisos para administrar el evento asociado.

No es posible administrar auspiciantes pertenecientes a eventos de otros usuarios.

---

## Estado Actual

Implementado:

- Entidad Auspiciante.
- Relación con Evento.
- Configuración en Entity Framework.
- Repositorio.
- Servicio.
- Controlador.
- Listado de auspiciantes.
- Alta de auspiciantes.
- Edición de auspiciantes.
- Eliminación con confirmación.
- Gestión de imágenes.
- Vista previa integrada al evento.
- Validación de acceso del organizador.

Pendiente:

- Reordenamiento manual de auspiciantes.
- Enlaces externos.
- Redes sociales.
- Estadísticas de visualización.
- Integración con patrocinadores.