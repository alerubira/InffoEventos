# Módulo de Promociones

## Objetivo

El módulo de promociones permite administrar códigos promocionales que pueden aplicarse a futuras compras de planes o servicios dentro de InffoEventos.

Su objetivo principal es:

* Realizar pruebas del flujo de pagos sin utilizar dinero real.
* Crear campañas promocionales.
* Otorgar descuentos temporales.
* Permitir activaciones gratuitas mediante descuentos del 100%.

---

# Arquitectura

El módulo sigue la arquitectura utilizada en el proyecto:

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

* PromocionController
* IPromocionService
* PromocionService
* IPromocionRepository
* PromocionRepository
* Modelo Promocion

---

# Entidad Promocion

La entidad almacena la información necesaria para gestionar descuentos.

## Campos

| Campo               | Descripción                            |
| ------------------- | -------------------------------------- |
| IdPromocion         | Identificador único                    |
| Codigo              | Código promocional                     |
| Descripcion         | Descripción interna                    |
| PorcentajeDescuento | Valor entre 0 y 100                    |
| FechaInicio         | Inicio de vigencia                     |
| FechaFin            | Fin de vigencia                        |
| CantidadMaximaUsos  | Límite opcional de usos                |
| CantidadUsos        | Cantidad utilizada                     |
| Activa              | Indica si la promoción está habilitada |
| FechaCreacion       | Fecha de creación                      |

---

# Reglas de negocio

## Código único

No se permite crear promociones con códigos duplicados.

Ejemplo:

```text
TEST100
LANZAMIENTO50
VERANO2026
```

---

## Porcentaje válido

El porcentaje de descuento debe estar entre:

```text
0 y 100
```

---

## Fechas válidas

La fecha de fin debe ser posterior a la fecha de inicio.

---

## Cantidad de usos

Al crear una promoción:

```text
CantidadUsos = 0
```

La actualización se realizará automáticamente cuando la promoción sea utilizada.

---

# Casos de uso previstos

## Pruebas internas

Ejemplo:

Código:

```text
TEST100
```

Descuento:

```text
100%
```

Permite probar el flujo completo de compra sin generar pagos reales.

---

## Promociones de lanzamiento

Ejemplo:

Código:

```text
LANZAMIENTO50
```

Descuento:

```text
50%
```

Aplicable durante un período determinado.

---

## Beneficios especiales

Ejemplo:

```text
VIP2026
```

Permite otorgar descuentos exclusivos a determinados usuarios.

---

# Integración futura con pagos

El módulo de promociones fue diseñado para integrarse posteriormente con el sistema de pagos.

Flujo previsto:

```text
Usuario selecciona plan
        ↓
Aplica código promocional
        ↓
Se calcula monto final
        ↓
Monto final > 0
        → Mercado Pago

Monto final = 0
        → Activación directa
```

---

# Estado actual

Implementado:

* Entidad Promocion
* CRUD administrativo
* Validación de código único
* Validación de fechas
* Validación de porcentaje
* Navegación desde el panel administrativo

Pendiente:

* Aplicación de promociones en compras
* Control de usos
* Integración con pagos
* Reportes y estadísticas
* Auditoría de utilización

```
```
