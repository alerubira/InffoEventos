# Gestión de Tipos de Pago para Auspiciantes

## Objetivo

El módulo de Tipos de Pago para Auspiciantes permite a los organizadores  publicar listas de Auspiciantes propios dentro de InffoEventos.

Este módulo constituye la base del futuro sistema de pagos y suscripciones de la plataforma.

---

# Funcionalidades

El personal autorizado podrá:

* Crear tipos de pago para auspiciantes.
* Modificar tipos de pago para auspiciantes.
* Eliminar tipos de pago para auspiciantes.
* Consultar los tipos de pago disponibles.

---

# Finalidad

Cada tipo de pago define las cantidades de auspiciante que podra exibir un evento.

Actualmente permite configurar:

* Precio.
* Cantidad de auspicianes.

En futuras versiones podrá ampliarse para incluir:

* Cantidad de auspiciantes incluidos.
* Beneficios premium.
* Destacados en la página principal.
* Publicidad adicional.
* Promociones especiales.

---

# Arquitectura

El módulo sigue la arquitectura estándar del proyecto:

```text
Controller
    ↓
Service
    ↓
Repository
    ↓
Base de Datos
```

Componentes implementados:

* TipoPagoAuspicianteController
* ITipoPagoAuspicianteService
* TipoPagoAuspicianteService
* ITipoPagoAuspicianteRepository
* TipoPagoAuspicianteRepository
* Modelo TipoPagoAuspiciante

---

# Entidad TipoPagoAuspiciante

La entidad representa un plan comercial para eventos.

## Información almacenada

| Campo                 | Descripción                               |
| ---------------- |     ----------------------------------------- |
| Id                    | Identificador único                       |                         |
| Precio                | Importe a pagar                           |
| CantidadAuspiciantes  | Cantidad de Auspiciantes a incluir                         |
| Estado               | Indica si el plan se encuentra disponible |

---

# Ejemplos

## Plan Básico

```text
Precio: $5.000
Auspiciantes: 30
```

---


---



---

# Relación con Eventos

Cuando un organizador contrate un plan:

```text
Evento
    ↓
TipoPagoAuspiciante
```

El sistema utilizará la configuración del tipo de pago para:

* Calcular el monto a cobrar.
* Determinar la cantidad de auspiciantes.
* Aplicar promociones.
* Generar futuros pagos.

---

# Integración futura con Promociones

Flujo previsto:

```text
Seleccionar plan
        ↓
Aplicar promoción
        ↓
Calcular monto final
        ↓
Generar pago
```

Ejemplo:

```text
Plan: $10.000
Promoción: 50%
Total: $5.000
```

---

# Integración futura con Mercado Pago

Flujo previsto:

```text
Seleccionar TipoPagoAuspiciante
        ↓
Aplicar Promoción
        ↓
Calcular Total
        ↓
Mercado Pago
        ↓
Permitir crear auspiciantes
```

Si el total es:

```text
0
```

la activación podrá realizarse sin generar una operación de cobro.

---

# Reglas de negocio previstas

## Duración acumulativa

Si un organizador adquiere un nuevo plan:

Podra crear mas auspiciantes

## Historial

Cada contratación quedará registrada para:

* Auditoría.
* Reportes.
* Estadísticas.
* Control de renovaciones.

---

# Estado actual

Implementado:

* Gestión de Tipos de Pago para Auspiciantes.
* Alta.
* Baja.
* Consulta.
* Validaciones de negocio.
* Integración con menú administrativo.

Pendiente:

* Contratación por organizadores.
* Generación de pagos.
* Integración con Mercado Pago.
* Renovaciones automáticas.
* Historial de contrataciones.

```
```
