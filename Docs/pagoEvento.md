# Módulo de Pago de Publicación de Eventos

## Objetivo

El módulo de **Pago de Eventos** permite gestionar el pago requerido para publicar o extender la publicación de un evento dentro de la plataforma.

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
PagoEventoService
    │
    ├── Validar evento
    ├── Validar tipo de pago
    ├── Validar promoción
    ├── Recalcular importes
    ├── Configurar pago
    ├── Registrar datos de facturación
    ├── Actualizar evento
    └── Registrar pago
```

---

# Responsabilidades

## PagoEventoController

Responsable únicamente de:

* Mostrar el formulario.
* Cargar los tipos de pago disponibles.
* Recibir el formulario.
* Delegar toda la lógica al `PagoEventoService`.
* Mostrar errores de negocio.
* Redireccionar al finalizar correctamente.
* Permitir al administrador consultar y filtrar los pagos registrados.

No contiene reglas de negocio.

---

## PagoEventoService

Es el orquestador principal del proceso.

Responsabilidades:

* Validar el evento.
* Validar el propietario.
* Validar el tipo de pago.
* Validar promociones.
* Recalcular importes.
* Configurar el pago.
* Registrar los datos de facturación.
* Actualizar el estado del evento.
* Registrar el pago dentro de una transacción.
* Obtener pagos registrados según los filtros solicitados por el administrador.

---

# Flujo de la transacción

```text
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
Registrar datos de facturación
       ↓
ActualizarEvento()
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

* Exista.
* Pertenezca al usuario autenticado.
* No se encuentre cancelado.
* No tenga un pago pendiente de publicación.

---

## Tipo de pago

Se verifica que:

* Exista.
* Continúe activo.

El precio nunca se obtiene desde el navegador.

Siempre se utiliza el precio almacenado en la base de datos.

---

## Promoción

Cuando el usuario ingresa un código:

Se valida:

* Existencia.
* Estado activo.
* Fecha de inicio.
* Fecha de finalización.
* Cantidad máxima de usos.

Además:

* Se verifica que el Id recibido coincida con la promoción encontrada.
* Se recalculan todos los importes.
* Se incrementa la cantidad de usos.

---

## Datos de facturación

Cuando el organizador indica que requiere factura:

* Se solicitan los datos de facturación correspondientes.
* Los datos se asocian al pago realizado.
* La información es validada nuevamente en el servidor.
* La factura posteriormente puede ser gestionada por el administrador y enviada al organizador.

Si el organizador indica que no requiere factura, no se solicitan los datos de facturación correspondientes.

---

# Seguridad

El servidor nunca confía en los datos enviados por el navegador.

Antes de guardar el pago se verifica nuevamente:

* Evento.
* Propietario.
* Tipo de pago.
* Promoción.
* Precio.
* Descuento.
* Importe final.
* Datos relacionados con la facturación.

Esto evita modificaciones mediante herramientas del navegador o llamadas manuales a los endpoints.

---

# Estados del pago

El pago utiliza el enum `EstadoPago`.

```text
Pendiente = 1
Aprobado  = 2
Rechazado = 3
Cancelado = 4
```

## Importe final $0

Cuando el importe final es cero:

```text
EstadoPago.Aprobado
```

No requiere integración con un proveedor de pagos.

---

## Importe final mayor a $0

Cuando el importe final es mayor a cero:

```text
EstadoPago.Pendiente
```

El pago queda preparado para la futura integración con Mercado Pago u otro proveedor.

---

# Actualización del evento

## Evento nuevo (Borrador)

Se establece:

* `FechaInicioPublicacion` = fecha actual.
* `FechaFinPublicacion` = fecha actual + duración contratada.
* `Estado` = `PendientePublicacion`.

---

## Evento publicado

Se conserva la fecha de inicio.

Únicamente se extiende la fecha de vencimiento según la duración del tipo de pago contratado.

---

# Gestión administrativa de pagos

El administrador dispone de una vista para consultar los pagos de publicación de eventos.

La tabla de pagos puede actualizarse mediante consultas AJAX sin recargar la página completa.

Los filtros disponibles son:

* Requiere factura.
* Factura entregada.
* Estado del pago.

---

## Filtro de facturación

Permite consultar separadamente los pagos según si requieren factura.

Opciones:

```text
Todas
Requieren Factura
No Requieren Factura
```

El filtro utiliza el parámetro:

```text
factura
```

Los valores posibles son:

```text
true
false
```

---

## Filtro de factura entregada

Permite consultar los pagos según si la factura ya fue entregada.

Opciones:

```text
Todas
Factura Entregada
Factura No Entregada
```

El filtro utiliza el parámetro:

```text
facturaEntregada
```

Los valores posibles son:

```text
true
false
```

---

## Filtro por estado

Permite consultar los pagos según su estado.

Las opciones se generan directamente a partir del enum `EstadoPago`, evitando duplicar manualmente los valores en la vista.

Estados actuales:

```text
Pendiente
Aprobado
Rechazado
Cancelado
```

El filtro utiliza el parámetro:

```text
estado
```

y envía el valor numérico correspondiente al enum.

---

# Consultas AJAX de filtros

Cada filtro realiza su propia consulta AJAX.

Por ejemplo:

```text
/PagoEvento/Filtrar?factura=true
```

o:

```text
/PagoEvento/Filtrar?facturaEntregada=true
```

o:

```text
/PagoEvento/Filtrar?estado=2
```

Cuando se selecciona la opción correspondiente a todos los registros, se consulta:

```text
/PagoEvento/Filtrar
```

En ese caso los parámetros llegan como `null`.

Actualmente los filtros son **independientes**. Cada consulta aplica únicamente el criterio enviado.

Por ejemplo, seleccionar `Requieren Factura` realiza una consulta por `factura`, sin combinarla con el valor seleccionado en `Factura Entregada` o `Estado`.

---

# Obtención de pagos

El `PagoEventoService` centraliza la consulta de los pagos.

El método:

```text
ObtenerTodosPagosEvento(
    bool? factura,
    bool? facturaEntregada,
    EstadoPago? estado
)
```

determina qué consulta ejecutar según el parámetro recibido.

El orden de evaluación actual es:

```text
factura
   ↓
facturaEntregada
   ↓
estado
   ↓
todos los pagos
```

Cuando no se especifica ningún filtro, se obtienen todos los pagos registrados.

---

# Arquitectura

```text
Controller
      │
      ▼
PagoEventoService
      │
      ├── EventoRepository
      ├── PromocionService
      ├── TipoPagoEventoService
      ├── PagoEventoRepository
      └── AppDbContext
```

El `Service` concentra toda la lógica de negocio.

Los repositorios únicamente acceden a los datos.

---

# Diseño

Se optó por dividir la lógica en métodos privados con una única responsabilidad.

## ValidarEventoAsync()

Valida:

* Existencia del evento.
* Propietario.
* Estado del evento.
* Condiciones necesarias para iniciar el proceso de pago.

---

## ValidarTipoPagoAsync()

Obtiene y valida el tipo de pago seleccionado.

También permite obtener el precio y la duración almacenados en la base de datos.

---

## AplicarPromocionAsync()

Valida la promoción y recalcula los importes.

---

## ConfigurarPago()

Inicializa los datos internos del pago.

---

## ActualizarEvento()

Actualiza las fechas de publicación y el estado del evento de acuerdo con el tipo de operación realizada.

---

## ObtenerTodosPagosEvento()

Obtiene los pagos para la administración según los filtros solicitados:

* Facturación requerida.
* Factura entregada.
* Estado del pago.
* Todos los pagos.

---

# Beneficios

* Separación de responsabilidades.
* Código fácil de mantener.
* Validaciones centralizadas.
* Seguridad frente a manipulación del cliente.
* Datos de facturación asociados al pago.
* Gestión administrativa de facturas.
* Filtros administrativos mediante AJAX.
* Preparado para futuras pasarelas de pago.
* Preparado para nuevas promociones.
* Fácil incorporación de nuevos tipos de pago.
* Fácil incorporación de nuevos estados de pago.

---

# Mejoras futuras

* Integración con Mercado Pago.
* Registro de auditoría.
* Webhooks.
* Expiración automática de pagos pendientes.
* Historial completo de renovaciones.
* Reversión automática del uso de promociones cuando un pago sea cancelado.
* Notificación automática al organizador cuando la factura sea enviada.
* Combinación de múltiples filtros administrativos en una única consulta.
