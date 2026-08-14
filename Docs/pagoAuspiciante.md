# Módulo de Pago de Auspiciantes de Eventos

## Objetivo

El módulo de Pago de Auspiciantes permite gestionar el pago requerido para publicar o extender la cantidad de auspiciantes de un evento dentro de la plataforma.

Toda la lógica crítica se ejecuta del lado del servidor. Los datos enviados desde el navegador nunca se consideran confiables y son nuevamente validados antes de registrar el pago.

---

# Flujo general

```
Auspicianes
    │
    ▼
Seleccionar tipo de pago
    │
    ▼
Ingresar código de promoción (opcional)
    │
    ▼
Validación AJAX de la promoción
    │
    ▼
Envío del formulario
    │
    ▼
PagoAuspicianteService
    │
    ├── Validar evento
    ├── Validar tipo de pago
    ├── Validar promoción
    ├── Recalcular importes
    ├── 
    └── Registrar pago
```

---

# Responsabilidades

## PagoAuspicianteController

Responsable únicamente de:

- Mostrar el formulario.
- Cargar los tipos de pago disponibles.
- Recibir el formulario.
- Delegar toda la lógica al PagoAuspicianteService.
- Mostrar errores de negocio.
- Redireccionar al finalizar correctamente.

No contiene reglas de negocio.

---

## PagoAuspicianteService

Es el orquestador principal del proceso.

Responsabilidades:

- Validar el evento.
- Validar el propietario.
- Validar el tipo de pago.
- Validar promociones.
- Recalcular importes.
- Configurar el pago.
- Registrar el pago dentro de una transacción.

---

# Flujo de la transacción

```
BeginTransaction

↓

ValidarEventoAsync()

↓

ValidarTipoPagoAsync()

↓

AplicarPromocionAsync()

↓

ConfigurarPago()

↓



↓

Crear PagoEvento

↓

SaveChanges()

↓

Commit()
```

---

# Validaciones realizadas

## Evento

Se verifica que:

- Exista.
- Pertenezca al usuario autenticado.
- No se encuentre cancelado.
- No tenga un pago pendiente de publicación.

---

## Tipo de pago

Se verifica que:

- Exista.
- Continúe activo.

El precio nunca se obtiene desde el navegador.

Siempre se utiliza el precio almacenado en la base de datos.

---

## Promoción

Cuando el usuario ingresa un código:

Se valida:

- Existencia.
- Estado activo.
- Fecha de inicio.
- Fecha de finalización.
- Cantidad máxima de usos.

Además:

- Se verifica que el Id recibido coincida con la promoción encontrada.
- Se recalculan todos los importes.
- Se incrementa la cantidad de usos.

---

# Seguridad

El servidor nunca confía en los datos enviados por el navegador.

Antes de guardar el pago se verifica nuevamente:

- Evento.
- Propietario.
- Tipo de pago.
- Promoción.
- Precio.
- Descuento.
- Importe final.

Esto evita modificaciones mediante herramientas del navegador o llamadas manuales a la API.

---

# Estados del pago

Si el importe final es:

## $0

```
EstadoPago.Aprobado
```

No requiere integración con un proveedor de pagos.

---

## Mayor a $0

```
EstadoPago.Pendiente
```

Queda preparado para la futura integración con Mercado Pago u otro proveedor.

---


# Arquitectura

```
Controller
      │
      ▼
PagoAuspicianteService
      │
      ├── AuspicianteRepository
      ├── PromocionService
      ├── TipoPagoAuspicianteService
      └── AppDbContext
```

El Service concentra toda la lógica de negocio.

Los repositorios únicamente acceden a los datos.

---

# Diseño

Se optó por dividir la lógica en métodos privados con una única responsabilidad.

## ValidarEventoAsync()

Valida el evento y la autorización del usuario.

---

## ValidarTipoPagoAsync()

Obtiene y valida el tipo de pago seleccionado.

---

## AplicarPromocionAsync()

Valida la promoción y recalcula los importes.

---

## ConfigurarPago()

Inicializa los datos internos del pago.

---



---

# Beneficios

- Separación de responsabilidades.
- Código fácil de mantener.
- Validaciones centralizadas.
- Seguridad frente a manipulación del cliente.
- Preparado para futuras pasarelas de pago.
- Preparado para nuevas promociones.
- Fácil incorporación de nuevos tipos de pagoAuspiciante.

---

# Mejoras futuras

- Integración con Mercado Pago.
- Registro de auditoría.
- Webhooks.
- Expiración automática de pagos pendientes.
- Historial completo de renovaciones.
- Reversión automática del uso de promociones cuando un pago sea cancelado.
# Módulo de Pago de Publicación de Auspiciantes

## Objetivo

El módulo de Pago de Auspiciantes permite gestionar el pago requerido para publicar o extender la cantidad de auspiciantes de un evento dentro de la plataforma.

Toda la lógica crítica se ejecuta del lado del servidor. Los datos enviados desde el navegador nunca se consideran confiables y son nuevamente validados antes de registrar el pago.

El módulo también permite gestionar los datos de facturación asociados al pago y el posterior envío de la factura al organizador.

---

# Flujo general

```text
Evento
    │
    ▼
Seleccionar tipo de pago
    │
    ▼
Ingresar código de promoción (opcional)
    │
    ▼
Validación AJAX de la promoción
    │
    ▼
Indicar si requiere factura
    │
    ├── No
    │
    └── Sí
         │
         ▼
    Ingresar datos de facturación
    │
    ▼
Envío del formulario
    │
    ▼
PagoAuspicianteService
    │
    ├── Validar evento
    ├── Validar tipo de pago
    ├── Validar promoción
    ├── Recalcular importes
    ├── Configurar pago
    ├── Registrar datos de facturación
    ├── 
    └── Registrar pago