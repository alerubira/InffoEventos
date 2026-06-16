# Gestión de Auspiciantes de Eventos

## Descripción

Se incorpora la entidad **Auspiciante** para permitir asociar patrocinadores o colaboradores a un evento.

Los auspiciantes podrán mostrarse posteriormente en la vista pública y en la vista previa del evento.

---

## Objetivo

Permitir que los organizadores destaquen empresas, instituciones o personas que apoyan la realización de un evento.

---

## Estructura de Datos

### Tabla: `auspiciante`

| Campo                 | Tipo         | Descripción            |
| --------------------- | ------------ | ---------------------- |
| id_auspiciante        | int          | Identificador único    |
| id_evento             | int          | Evento asociado        |
| nombre                | varchar(150) | Nombre del auspiciante |
| datos_complementarios | varchar(150) | Información adicional  |
| imagen                | varchar(150) | Ruta de imagen o logo  |

---

## Relaciones

### Evento → Auspiciantes

Un evento puede tener múltiples auspiciantes.

```text
Evento
 └── Auspiciante 1
 └── Auspiciante 2
 └── Auspiciante N
```

### Navegación en Entidades

Evento:

```csharp
public ICollection<Auspiciante> Auspiciantes { get; set; }
```

Auspiciante:

```csharp
public Evento? Evento { get; set; }
```

---

## Uso Previsto

Los auspiciantes serán utilizados para:

* Vista previa de eventos.
* Página pública del evento.
* Material promocional futuro.
* Integraciones futuras con patrocinadores.

---

## Imágenes

Cuando un auspiciante no posea una imagen asociada se utilizará temporalmente:

```text
wwwroot/img/defaults/banner-default.png
```

Hasta implementar imágenes específicas para auspiciantes.

---

## Estado Actual

Implementado:

* Entidad Auspiciante.
* Relación con Evento.
* Configuración en Entity Framework.

Pendiente:

* ABM de auspiciantes.
* Carga de imágenes propias.
* Gestión desde panel organizador.
* Enlaces externos del auspiciante.
