# Pago de Auspiciantes

## Descripción

Se incorpora la estructura necesaria para administrar los pagos relacionados con la capacidad de auspiciantes de un evento.

Cada pago permite ampliar la cantidad de auspiciantes disponibles durante un período determinado.

---

## Objetivo

Permitir monetizar la incorporación de auspiciantes mediante planes de contratación.

---

## Funcionamiento

Los pagos se encuentran asociados a un evento.

Cada pago registra la contratación realizada por el organizador.

La cantidad de auspiciantes disponibles dependerá de los planes contratados.

---

## Modelo

El módulo contempla una entidad específica para almacenar la información del pago.

Entre otros datos pueden registrarse:

- Evento.
- Tipo de pago.
- Fecha.
- Importe.
- Estado.

---

## Flujo

1. Selección del plan.
2. Registro del pago.
3. Confirmación.
4. Actualización de la capacidad disponible.

---

## Consideraciones

La capacidad disponible para crear auspiciantes depende de los pagos realizados.

Cuando no existe capacidad suficiente, el sistema impide superar el límite permitido.

---

## Mejoras futuras

- Integración con pasarelas de pago.
- Facturación.
- Renovaciones automáticas.
- Historial completo de pagos.
- Promociones y descuentos.