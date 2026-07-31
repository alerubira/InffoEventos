# Eliminación de Auspiciantes

## Descripción

La eliminación de un auspiciante se realiza directamente desde la pantalla de edición.

No existe una vista exclusiva para eliminar registros.

---

## Objetivo

Reducir la cantidad de pasos necesarios para eliminar un auspiciante y ofrecer una experiencia de usuario más simple.

---

## Funcionamiento

Al presionar el botón **Eliminar**:

1. Se muestra una confirmación.
2. El usuario decide si continúa o cancela.
3. Si confirma, se envía una solicitud POST.
4. Se elimina el registro de la base de datos.
5. Se intenta eliminar la imagen asociada.

---

## Imágenes

La eliminación del archivo físico se realiza después de confirmar correctamente los cambios en la base de datos.

Esta estrategia evita inconsistencias entre la información almacenada y los archivos disponibles.

Si por algún motivo la imagen no puede eliminarse, el registro ya habrá sido eliminado correctamente y únicamente permanecerá un archivo sin uso.

---

## Seguridad

La eliminación utiliza una solicitud POST para evitar eliminaciones mediante enlaces directos.

La operación solo puede ser realizada por usuarios autorizados sobre sus propios eventos.

---

## Mejoras futuras

- Registro de incidencias cuando falle la eliminación de imágenes.
- Proceso automático para detectar imágenes huérfanas.
- Auditoría de eliminaciones.