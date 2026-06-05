# Gestión de Tipos de Pago para Eventos

## Objetivo

El módulo de Tipos de Pago para Eventos permite administrar los planes comerciales que podrán ser contratados por los organizadores para publicar y mantener eventos dentro de InffoEventos.

Este módulo constituye la base del futuro sistema de pagos y suscripciones de la plataforma.

---

# Funcionalidades

El personal autorizado podrá:

* Crear tipos de pago para eventos.
* Modificar tipos de pago para eventos.
* Eliminar tipos de pago para eventos.
* Consultar los tipos de pago disponibles.

---

# Finalidad

Cada tipo de pago define las condiciones comerciales que se aplicarán al contratar un evento.

Actualmente permite configurar:

* Precio.
* Duración del servicio.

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

* TipoPagoEventoController
* ITipoPagoEventoService
* TipoPagoEventoService
* ITipoPagoEventoRepository
* TipoPagoEventoRepository
* Modelo TipoPagoEvento

---

# Entidad TipoPagoEvento

La entidad representa un plan comercial para eventos.

## Información almacenada

| Campo            | Descripción                               |
| ---------------- | ----------------------------------------- |
| IdTipoPagoEvento | Identificador único                       |
| Nombre           | Nombre del plan                           |
| Precio           | Importe a pagar                           |
| CantidadDias     | Duración del plan                         |
| Estado           | Indica si el plan se encuentra disponible |

---

# Ejemplos

## Plan Básico

```text
Nombre: Básico
Precio: $5.000
Duración: 30 días
```

---

## Plan Profesional

```text
Nombre: Profesional
Precio: $12.000
Duración: 90 días
```

---

## Plan Premium

```text
Nombre: Premium
Precio: $20.000
Duración: 180 días
```

---

# Relación con Eventos

Cuando un organizador contrate un plan:

```text
Evento
    ↓
TipoPagoEvento
```

El sistema utilizará la configuración del tipo de pago para:

* Calcular el monto a cobrar.
* Determinar la fecha de vencimiento del evento.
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
Seleccionar TipoPagoEvento
        ↓
Aplicar Promoción
        ↓
Calcular Total
        ↓
Mercado Pago
        ↓
Activar Evento
```

Si el total es:

```text
0
```

la activación podrá realizarse sin generar una operación de cobro.

---

# Reglas de negocio previstas

## Duración acumulativa

Si un organizador adquiere un nuevo plan antes del vencimiento:

```text
Nueva fecha fin =
Fecha fin actual +
Duración contratada
```

De esta forma el usuario no pierde tiempo previamente adquirido.

---

## Historial

Cada contratación quedará registrada para:

* Auditoría.
* Reportes.
* Estadísticas.
* Control de renovaciones.

---

# Estado actual

Implementado:

* Gestión de Tipos de Pago para Eventos.
* Alta.
* Baja.
* Consulta.
* Validaciones de negocio.
* Integración con menú administrativo.

Pendiente:

* Edición.
* Contratación por organizadores.
* Generación de pagos.
* Aplicación de promociones.
* Integración con Mercado Pago.
* Renovaciones automáticas.
* Historial de contrataciones.
* Control de vencimientos.

```
```
