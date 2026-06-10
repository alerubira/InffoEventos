# SlugHelper

## Descripción

`SlugHelper` es una clase auxiliar estática encargada de generar URLs amigables (slugs) a partir de nombres o títulos.

Su objetivo es transformar textos con espacios, acentos o caracteres especiales en identificadores seguros para utilizar en rutas web, mejorando la legibilidad de las URLs y el posicionamiento en buscadores (SEO).

La responsabilidad de verificar la unicidad del slug no forma parte de esta clase y debe implementarse en la capa de servicios o repositorios.

---

## Ubicación

```text
Helpers/SlugHelper.cs
```

---

## Funcionalidades

### GenerarSlug

Convierte un texto en un slug válido para ser utilizado en URLs.

#### Firma

```csharp
public static string GenerarSlug(string texto)
```

#### Proceso realizado

1. Convierte el texto a minúsculas.
2. Elimina espacios al inicio y al final.
3. Remueve acentos y caracteres diacríticos.
4. Reemplaza caracteres especiales por espacios.
5. Convierte espacios consecutivos en un único guion (`-`).
6. Elimina guiones repetidos.
7. Elimina guiones al inicio y al final.
8. Retorna un slug limpio y compatible con URLs.

#### Ejemplos

| Texto Original       | Slug Generado        |
| -------------------- | -------------------- |
| Festival de Música   | festival-de-musica   |
| Expo Tecnología 2026 | expo-tecnologia-2026 |
| ¡Evento Especial!    | evento-especial      |
| Feria & Negocios     | feria-negocios       |
| Rock/Roll Fest       | rock-roll-fest       |
| Peña Folklórica      | pena-folklorica      |

---

## Dependencias

### Regex

Utilizado para:

* Reemplazar caracteres especiales.
* Convertir espacios en guiones.
* Eliminar guiones duplicados.

### NormalizationForm

Utilizado para remover acentos y caracteres diacríticos.

### CharUnicodeInfo

Utilizado para identificar y eliminar marcas de acentuación durante el proceso de normalización.

---

## Beneficios

* URLs limpias y legibles.
* Mejora del SEO.
* Centralización de la lógica de generación de slugs.
* Reutilización en cualquier módulo del sistema.
* Independencia de la capa de acceso a datos.
* Facilidad para realizar pruebas unitarias.

---

## Caso de Uso

Durante la creación de un evento:

```csharp
var slug = SlugHelper.GenerarSlug(evento.titulo);

evento.slug = slug;
```

Resultado:

```text
festival-de-musica
```

Posteriormente, la capa de servicios puede verificar si el slug ya existe y generar una variante única en caso necesario.

---

## Consideraciones

* La clase no realiza consultas a la base de datos.
* La validación de unicidad debe implementarse en la lógica de negocio.
* Se recomienda mantener un índice único sobre la columna `slug` para garantizar la integridad de los datos.
* La clase puede reutilizarse para cualquier entidad que requiera URLs amigables.
* Su única responsabilidad es transformar texto en un slug válido.
