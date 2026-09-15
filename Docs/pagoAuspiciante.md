# Módulo de Pago de Auspiciantes de Eventos

## Objetivo

El módulo de Pago de Auspiciantes permite gestionar el pago asociado a la contratación o extensión de auspiciantes de un evento dentro de la plataforma.

Toda la lógica crítica se ejecuta del lado del servidor. Los datos enviados desde el navegador nunca se consideran confiables y son nuevamente validados antes de registrar el pago.

El módulo también permite gestionar los datos de facturación asociados al pago y controlar posteriormente la entrega de la factura al organizador.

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
   ├── Validar propietario
   ├── Validar tipo de pago
   ├── Validar promoción
   ├── Recalcular importes
   ├── Configurar pago
   ├── Registrar datos de facturación
   └── Registrar pago
```

---

# Responsabilidades

## PagoAuspicianteController

Responsable únicamente de:

* Mostrar el formulario.
* Cargar los tipos de pago disponibles.
* Recibir el formulario.
* Delegar la lógica al `PagoAuspicianteService`.
* Mostrar errores de negocio.
* Redireccionar al finalizar correctamente.
* Recibir las solicitudes AJAX de filtrado.
* Devolver la vista parcial con los resultados.

No contiene reglas de negocio.

---

## PagoAuspicianteService

Es el orquestador principal del proceso.

Responsabilidades:

* Validar el evento.
* Validar el propietario del evento.
* Validar el estado del evento.
* Validar el tipo de pago.
* Validar promociones.
* Recalcular importes.
* Configurar el estado del pago.
* Registrar datos de facturación.
* Registrar el pago dentro de una transacción.
* Obtener los pagos para la administración.
* Obtener un pago por su identificador.
* Marcar una factura como entregada.

---

# Flujo de la transacción

La creación del pago se realiza dentro de una transacción de base de datos.

```text
BeginTransaction
      │
      ▼
ValidarEventoAsync()
      │
      ▼
ValidarTipoPagoAsync()
      │
      ▼
AplicarPromocionAsync()
      │
      ▼
ConfigurarPago()
      │
      ▼
Validar datos de facturación
      │
      ▼
Registrar DatosFacturacion
      │
      ▼
Registrar PagoAuspiciante
      │
      ▼
SaveChanges()
      │
      ▼
Commit()
```

De esta manera, el registro del pago y los datos de facturación forman parte de la misma operación.

---

# Validaciones realizadas

## Evento

Antes de crear el pago se obtiene el evento completo y se verifica que:

* Exista.
* Pertenezca al usuario autenticado.
* Se encuentre en estado `PendientePublicacion` o `Publicado`.

Si el evento no pertenece al usuario autenticado, la operación finaliza con un error de autorización.

---

## Tipo de pago

Se verifica que:

* Exista.
* Continúe activo.

El precio nunca se obtiene desde el navegador.

El importe original se establece utilizando el precio almacenado en el tipo de pago:

```csharp
model.importeOriginal = tipoPago.Precio;
```

---

## Promoción

El código de promoción es opcional.

Si no se ingresa ningún código:

```text
importeOriginal = precio del tipo de pago
importeDescuento = 0
importeFinal = importeOriginal
```

Cuando se ingresa un código, se obtiene una promoción válida mediante `PromocionService`.

Se valida:

* Existencia.
* Estado activo.
* Fecha de inicio.
* Fecha de finalización.
* Cantidad máxima de usos.

Además, se verifica que el identificador de promoción recibido coincida con la promoción encontrada.

El descuento se calcula nuevamente en el servidor:

```csharp
model.importeDescuento =
    Math.Round(
        model.importeOriginal *
        promocion.PorcentajeDescuento / 100m,
        2);
```

Luego se calcula:

```text
importeFinal = importeOriginal - importeDescuento
```

Finalmente se incrementa la cantidad de usos de la promoción.

---

# Datos de facturación

El usuario puede indicar si el pago requiere factura.

## No requiere factura

No se registran datos de facturación asociados al pago.

## Requiere factura

El usuario debe proporcionar los datos de facturación.

El servidor verifica que `DatosFacturacion` exista antes de registrar el pago.

Si se indicó que requiere factura pero no se proporcionaron los datos correspondientes, la operación es rechazada.

Los datos de facturación se registran junto con el pago dentro de la misma transacción.

---

# Configuración del pago

Antes de guardar el pago se establece la fecha:

```csharp
model.fechaPago = DateTime.Now;
```

El estado se determina según el importe final.

---

# Estados del pago

## Importe final igual a $0

```csharp
EstadoPago.Aprobado
```

Cuando la promoción cubre el importe completo, el pago queda aprobado y no requiere actualmente una integración con un proveedor de pagos.

---

## Importe final mayor a $0

```csharp
EstadoPago.Pendiente
```

El pago queda pendiente, preparado para una futura integración con Mercado Pago u otro proveedor.

---

# Administración de pagos

Los administradores pueden consultar los pagos de auspiciantes y aplicar filtros.

Los filtros disponibles son:

1. Requiere factura.
2. Factura entregada.
3. Estado del pago.

Los filtros funcionan mediante solicitudes AJAX y actualizan únicamente la tabla de pagos.

---

# Filtros AJAX

Los tres filtros son **independientes**.

Cuando el administrador modifica un filtro, se realiza una solicitud específica al endpoint:

```text
/PagoAuspiciante/Filtrar
```

con el parámetro correspondiente.

## Filtro por factura

Ejemplos:

```text
/PagoAuspiciante/Filtrar?factura=true
```

```text
/PagoAuspiciante/Filtrar?factura=false
```

Si se selecciona `Todas`:

```text
/PagoAuspiciante/Filtrar
```

El repositorio utiliza:

```csharp
ObtenerRequiereFacturacion()
```

o:

```csharp
ObtenerNoRequiereFacturacion()
```

---

## Filtro por factura entregada

Ejemplos:

```text
/PagoAuspiciante/Filtrar?facturaEntregada=true
```

```text
/PagoAuspiciante/Filtrar?facturaEntregada=false
```

Si se selecciona `Todas`, se solicita nuevamente el listado completo.

El repositorio utiliza:

```csharp
ObtenerFacturaEntregada()
```

o:

```csharp
ObtenerFacturaNoEntregada()
```

Para las facturas no entregadas se consideran los pagos que requieren factura y todavía no tienen la factura entregada.

---

## Filtro por estado

El estado se obtiene directamente del enum `EstadoPago`.

Los valores disponibles son:

```text
1 - Pendiente
2 - Aprobado
3 - Rechazado
4 - Cancelado
```

Ejemplo:

```text
/PagoAuspiciante/Filtrar?estado=2
```

El repositorio utiliza:

```csharp
ObtenerPorEstadoFactura(estado)
```

---

# Funcionamiento del endpoint de filtrado

El controlador recibe los tres parámetros como opcionales:

```csharp
public async Task<IActionResult> Filtrar(
    bool? factura,
    bool? facturaEntregada,
    EstadoPago? estado)
```

El acceso está restringido mediante la política:

```csharp
[Authorize(Policy = "Administrador")]
```

El controlador delega la búsqueda al servicio:

```csharp
_paoAuspicianteService
    .ObtenerTodosPagosAuspiciantes(
        factura,
        facturaEntregada,
        estado);
```

El resultado se devuelve mediante la vista parcial:

```text
PagoAuspiciante/_TablaPagosAuspiciante
```

---

# Lógica de selección de filtros

El servicio determina qué consulta ejecutar según el parámetro recibido.

```text
factura
   │
   ├── true  → ObtenerRequiereFacturacion()
   └── false → ObtenerNoRequiereFacturacion()

facturaEntregada
   │
   ├── true  → ObtenerFacturaEntregada()
   └── false → ObtenerFacturaNoEntregada()

estado
   │
   └── ObtenerPorEstadoFactura()

sin filtros
   │
   └── ObtenerTodosPagosAuspiciante()
```

El JavaScript envía solamente el filtro que fue modificado, por lo que en el funcionamiento normal no se combinan los tres criterios.

---

# JavaScript de filtrado

El archivo:

```text
wwwroot/js/PagoAuspiciante/filtrarPagosAuspiciante.js
```

utiliza una función común para realizar las solicitudes AJAX:

```javascript
filtrarPagosAuspiciante(
    parametro,
    valor,
    mensajeError
);
```

La función:

1. Construye la URL.
2. Ejecuta `fetch`.
3. Obtiene el HTML de la vista parcial.
4. Reemplaza el contenido de `tablaPagosAuspiciantes`.
5. Muestra un mensaje de error si la solicitud falla.

La tabla se actualiza sin recargar la página completa.

---

# Repositorio

El repositorio concentra exclusivamente el acceso a los datos.

Las consultas de administración utilizan una consulta base común:

```csharp
private IQueryable<PagoAuspiciante> ObtenerConsultaBase()
{
    return _context.PagoAuspiciante
        .Include(p => p.TipoPagoAuspiciante)
        .Include(p => p.Evento)
        .Include(p => p.Promocion);
}
```

Esto permite obtener la información relacionada necesaria para mostrar los pagos.

---

# Consultas disponibles

## Obtener todos

```csharp
ObtenerTodosPagosAuspiciante()
```

Obtiene todos los pagos de auspiciantes.

---

## Pagos que requieren factura

```csharp
ObtenerRequiereFacturacion()
```

Obtiene los pagos donde:

```text
factura = true
```

---

## Pagos que no requieren factura

```csharp
ObtenerNoRequiereFacturacion()
```

Obtiene los pagos donde:

```text
factura = false
```

---

## Facturas entregadas

```csharp
ObtenerFacturaEntregada()
```

Obtiene los pagos con factura entregada.

---

## Facturas no entregadas

```csharp
ObtenerFacturaNoEntregada()
```

Obtiene los pagos que requieren factura y todavía no fueron entregados.

---

## Pagos por estado

```csharp
ObtenerPorEstadoFactura(EstadoPago estado)
```

Obtiene los pagos cuyo estado coincide con el estado seleccionado.

---

# Consulta de un pago

El administrador puede obtener un pago específico mediante:

```csharp
ObtenerPagoAuspiciantePorId(int idPago)
```

La consulta incluye:

* Evento.
* Usuario del evento.
* Tipo de pago.
* Promoción.
* Datos de facturación.

Esto permite disponer de toda la información necesaria para la administración del pago.

---

# Gestión de factura entregada

El servicio permite marcar una factura como entregada mediante:

```csharp
ModificarPagoAuspiciante(int idPago)
```

El proceso:

1. Obtiene el pago.
2. Verifica que exista.
3. Verifica que el pago requiera factura.
4. Establece:

```csharp
pago.facturaEntregada = true;
```

5. Actualiza únicamente ese campo en la base de datos.

Si el pago no requiere factura, la operación es rechazada.

---

# Seguridad

El servidor nunca confía en los datos enviados por el navegador.

Antes de guardar el pago se verifica nuevamente:

* Evento.
* Propietario del evento.
* Estado del evento.
* Tipo de pago.
* Estado del tipo de pago.
* Precio.
* Promoción.
* Identificador de promoción.
* Descuento.
* Importe final.
* Datos de facturación.

Las acciones administrativas de filtrado se encuentran protegidas mediante la política:

```text
Administrador
```

Esto evita que un usuario no autorizado pueda acceder a la gestión administrativa de los pagos.

---

# Arquitectura

```text
Controller
      │
      ▼
PagoAuspicianteService
      │
      ├── PagoAuspicianteRepository
      ├── PromocionService
      ├── TipoPagoAuspicianteService
      ├── EventoRepository
      ├── UsuarioActualService
      └── AppDbContext
```

El `Service` concentra la lógica de negocio.

Los repositorios se encargan exclusivamente del acceso a los datos.

---

# Diseño

Se optó por dividir la lógica principal en métodos con responsabilidades específicas.

## ValidarEventoAsync()

Valida:

* Existencia del evento.
* Propietario.
* Estado permitido.

---

## ValidarTipoPagoAsync()

Obtiene y valida el tipo de pago seleccionado.

Comprueba que exista y se encuentre activo.

---

## AplicarPromocionAsync()

Se encarga de:

* Establecer el importe original.
* Validar el código de promoción.
* Verificar el identificador de promoción.
* Calcular el descuento.
* Calcular el importe final.
* Incrementar el uso de la promoción.

---

## ConfigurarPago()

Inicializa:

* Fecha del pago.
* Estado del pago.

El estado depende del importe final.

---

# Beneficios

* Separación de responsabilidades.
* Código más fácil de mantener.
* Validaciones centralizadas.
* Seguridad frente a manipulación del cliente.
* Uso del precio almacenado en base de datos.
* Cálculo de descuentos realizado en servidor.
* Gestión de datos de facturación.
* Control de entrega de facturas.
* Filtros administrativos mediante AJAX.
* Código reutilizable para los distintos filtros.
* Preparado para futuras pasarelas de pago.
* Preparado para nuevas promociones.
* Fácil incorporación de nuevos tipos de pago de auspiciantes.

---

# Mejoras futuras

* Integración con Mercado Pago.
* Confirmación automática de pagos.
* Webhooks.
* Expiración automática de pagos pendientes.
* Registro de auditoría.
* Historial completo de renovaciones y contrataciones.
* Envío automático de la factura al organizador.
* Notificación al organizador cuando la factura sea entregada.
* Reversión automática del uso de promociones cuando corresponda cancelar un pago.
