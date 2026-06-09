# SlugHelper

## Descripción

`SlugHelper` es una clase auxiliar estática encargada de generar URLs amigables (slugs) a partir de nombres o títulos de eventos.

Su objetivo es transformar textos con espacios, acentos o caracteres especiales en identificadores seguros para utilizar en rutas web, mejorando la legibilidad de las URLs y el posicionamiento en buscadores (SEO).

Además, incorpora un mecanismo para garantizar la unicidad de los slugs dentro de la base de datos.

---

## Ubicación

```text
Helpers/SlugHelper.cs
```

---

## Funcionalidades

### GenerarSlug

Convierte un texto en un slug válido.

#### Firma

```csharp
public static string GenerarSlug(string texto)
```

#### Proceso realizado

1. Convierte el texto a minúsculas.
2. Elimina espacios al inicio y final.
3. Remueve acentos y caracteres diacríticos.
4. Reemplaza espacios por guiones (`-`).
5. Elimina caracteres especiales no permitidos.
6. Elimina guiones repetidos.
7. Retorna un slug limpio y compatible con URLs.

#### Ejemplos

| Texto Original       | Slug Generado        |
| -------------------- | -------------------- |
| Festival de Música   | festival-de-musica   |
| Expo Tecnología 2026 | expo-tecnologia-2026 |
| ¡Evento Especial!    | evento-especial      |
| Feria & Negocios     | feria-negocios       |

---

### GenerarSlugUnico

Genera un slug único verificando los registros existentes en la base de datos.

#### Firma

```csharp
public static async Task<string> GenerarSlugUnico(
    string nombre,
    AppDbContext context)
```

#### Funcionamiento

1. Genera el slug base utilizando `GenerarSlug`.
2. Consulta los slugs existentes en la tabla de eventos.
3. Verifica si el slug ya existe.
4. Si no existe, lo devuelve directamente.
5. Si existe, agrega un sufijo numérico incremental.
6. Continúa hasta encontrar un slug disponible.

#### Ejemplos

Supongamos que ya existen los siguientes registros:

```text
festival-de-musica
festival-de-musica-1
festival-de-musica-2
```

Al intentar crear un nuevo evento con el mismo nombre:

```text
Festival de Música
```

El método devolverá:

```text
festival-de-musica-3
```

---

## Dependencias

### Entity Framework Core

Se utiliza para consultar los slugs existentes:

```csharp
context.Evento
```

### AppDbContext

Permite acceder a la tabla de eventos para validar la unicidad del slug.

### Regex

Utilizado para:

* Reemplazar espacios por guiones.
* Eliminar caracteres inválidos.
* Evitar guiones duplicados.

### NormalizationForm

Utilizado para remover acentos y caracteres especiales del alfabeto.

---

## Beneficios

* URLs más limpias y legibles.
* Mejora del SEO.
* Prevención de conflictos por URLs duplicadas.
* Centralización de la lógica de generación de slugs.
* Reutilización en cualquier módulo del sistema.

---

## Caso de Uso

Durante la creación de un evento:

```csharp
evento.slug = await SlugHelper.GenerarSlugUnico(
    evento.nombre,
    _context);
```

Resultado:

```text
https://misitio.com/evento/festival-de-musica
```

En caso de existir previamente:

```text
https://misitio.com/evento/festival-de-musica-1
```

---

## Consideraciones

* La validación de unicidad se realiza sobre la entidad `Evento`.
* Los slugs son sensibles a los registros existentes en la base de datos.
* Se recomienda mantener un índice único sobre la columna `slug` para garantizar la integridad de los datos.
* El método puede reutilizarse para otras entidades que requieran URLs amigables.
