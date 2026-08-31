# Vencimiento automático de eventos

## Descripción

InffoEventos cuenta con un proceso automático encargado de verificar diariamente los eventos que se encuentran en estado `Publicado` y determinar si deben pasar al estado `Vencido`.

El vencimiento puede producirse por dos motivos:

1. La fecha de realización del evento ya pasó.
2. Finalizó el período de publicación contratado.

El proceso se ejecuta automáticamente mediante un `BackgroundService` todos los días a las **00:05**.

---

## Motivos de vencimiento

Para diferenciar las causas por las cuales un evento pasa a `Vencido`, se utiliza el enum `MotivoVencimientoEvento`.

```csharp
public enum MotivoVencimientoEvento
{
    FechaEvento,
    FinPublicacion
}
```

### `FechaEvento`

Indica que la fecha programada para la realización del evento ya pasó.

### `FinPublicacion`

Indica que finalizó el período de publicación contratado para el evento.

---

## Modificación del ViewModel

`EventoModificarEstadoVM` incorpora el motivo de vencimiento como propiedad nullable:

```csharp
public MotivoVencimientoEvento? motivoVencimiento { get; set; }
```

El motivo es nullable porque `EventoModificarEstadoVM` también se utiliza para modificaciones de estado que no corresponden a un vencimiento.

Por ejemplo:

```text
Publicado
Cancelado
Suspendido_Momentaneamente
```

no requieren especificar un motivo de vencimiento.

---

# Repositorio de eventos

La detección de eventos vencidos se encuentra en `IEventoRepository` y su implementación `EventoRepository`.

Se utilizan consultas independientes para cada causa de vencimiento.

## Eventos vencidos por fecha del evento

El repositorio obtiene eventos que:

* se encuentran en estado `Publicado`;
* tienen una fecha de evento anterior a la fecha actual.

Conceptualmente:

```text
Estado = Publicado
+
FechaEvento < FechaActual
```

Estos eventos se procesan utilizando:

```csharp
MotivoVencimientoEvento.FechaEvento
```

---

## Eventos vencidos por finalización de publicación

El repositorio obtiene eventos que:

* se encuentran en estado `Publicado`;
* tienen `fechaFinPublicacion` vencida;
* o tienen `fechaFinPublicacion` igual a `null`.

Conceptualmente:

```text
Estado = Publicado
+
(
    FechaFinPublicacion < FechaActual
    OR
    FechaFinPublicacion = NULL
)
```

Estos eventos se procesan utilizando:

```csharp
MotivoVencimientoEvento.FinPublicacion
```

---

# Servicio `IVencimientoEventoService`

La lógica de vencimiento se centraliza mediante:

```csharp
IVencimientoEventoService
```

con el método:

```csharp
Task<ResultadoOperacion> VerificarEventosVencidosAsync();
```

Su implementación es:

```text
VencimientoEventoService
```

---

## Flujo de procesamiento

El servicio procesa las condiciones de vencimiento de manera secuencial.

### Primera etapa

Se consultan los eventos publicados cuya fecha de realización ya pasó.

Cada evento encontrado se procesa mediante:

```csharp
EventoModificarEstadoVM
```

estableciendo:

```csharp
estadoEvento = EstadoEvento.Vencido;
motivoVencimiento = MotivoVencimientoEvento.FechaEvento;
```

Luego se utiliza:

```csharp
IEventoService.ActualizarEstadoEvento(...)
```

para realizar el cambio de estado.

---

### Segunda etapa

Una vez procesados los eventos vencidos por fecha, se realiza una segunda consulta para buscar eventos publicados cuyo período de publicación haya finalizado.

Estos eventos se procesan estableciendo:

```csharp
estadoEvento = EstadoEvento.Vencido;
motivoVencimiento = MotivoVencimientoEvento.FinPublicacion;
```

---

## Procesamiento secuencial

Las consultas se realizan una después de la otra.

Esto evita la necesidad de mantener una colección de IDs procesados.

Por ejemplo, si un evento cumple ambas condiciones:

```text
Evento 10
Estado: Publicado

Fecha del evento: vencida
Fecha fin publicación: vencida
```

la primera consulta encuentra el evento y lo cambia:

```text
Publicado → Vencido
```

Cuando se ejecuta la segunda consulta, el evento ya no cumple:

```text
Estado = Publicado
```

por lo que no vuelve a ser encontrado.

De esta manera, el evento se procesa una sola vez durante la ejecución.

---

# Actualización del estado

El cambio de estado continúa centralizado en:

```csharp
IEventoService.ActualizarEstadoEvento(...)
```

El `VencimientoEventoService` no modifica directamente la entidad `Evento`.

Esto permite reutilizar la lógica existente de actualización de estado.

El flujo es:

```text
VencimientoEventoService
        ↓
EventoModificarEstadoVM
        ↓
IEventoService
        ↓
ActualizarEstadoEvento()
        ↓
Actualizar entidad
        ↓
Guardar cambios
```

---

# Notificación al organizador

La notificación continúa utilizando:

```csharp
IEnviarNotificacionEstadoEventoService
```

El método:

```csharp
Task<ResultadoOperacion> EnviarNotificacionOrganizadorAsync(
    string titulo,
    EstadoEvento estado,
    string email,
    MotivoVencimientoEvento? motivoVencimiento);
```

recibe ahora el motivo de vencimiento.

Esto permite generar un mensaje diferente dependiendo de la causa.

---

## Vencimiento por fecha del evento

Cuando:

```csharp
motivoVencimiento == MotivoVencimientoEvento.FechaEvento
```

el correo informa al organizador que la fecha programada para la realización del evento ya finalizó.

---

## Vencimiento por finalización de publicación

Cuando:

```csharp
motivoVencimiento == MotivoVencimientoEvento.FinPublicacion
```

el correo informa que finalizó el período de publicación contratado.

---

## Motivo nullable

Si el motivo es `null`, se utiliza un mensaje genérico de vencimiento.

Esto permite que el servicio de notificación continúe siendo reutilizable para otros cambios de estado.

---

# Manejo de errores

`VencimientoEventoService` utiliza:

```csharp
ILogger<VencimientoEventoService>
```

para registrar errores.

## Error individual

Si ocurre un error al procesar un evento, se registra mediante `LogError` y el servicio continúa con el siguiente evento.

Por ejemplo:

```text
Evento 1 → procesado
Evento 2 → error → registrar error
Evento 3 → procesado
Evento 4 → procesado
```

Un evento con problemas no impide procesar los demás.

---

## Error general

También existe un manejo de excepciones para errores generales del proceso, como problemas durante una consulta al repositorio.

En estos casos se registra el error y se devuelve:

```csharp
ResultadoOperacion.Fail(...)
```

Esto permite que el proceso automático pueda informar el error sin quedar detenido permanentemente.

---

# `VencimientoEventoBackgroundService`

La ejecución automática se encuentra implementada mediante:

```csharp
VencimientoEventoBackgroundService
```

que hereda de:

```csharp
BackgroundService
```

Su responsabilidad es únicamente ejecutar periódicamente:

```csharp
IVencimientoEventoService.VerificarEventosVencidosAsync()
```

No contiene lógica relacionada con las fechas ni modifica directamente los eventos.

---

## Uso de `IServiceScopeFactory`

El `BackgroundService` crea un nuevo scope para cada ejecución.

Esto permite resolver correctamente:

```csharp
IVencimientoEventoService
```

y sus dependencias `Scoped`, como repositorios y `DbContext`.

El flujo es:

```text
BackgroundService
        ↓
IServiceScopeFactory
        ↓
Nuevo Scope
        ↓
IVencimientoEventoService
        ↓
VencimientoEventoService
        ↓
Repositorio / EventoService
```

Al finalizar la ejecución, el scope es liberado.

---

# Horario de ejecución

El proceso se ejecuta diariamente a las:

```text
00:05
```

No se utiliza un intervalo fijo de 24 horas desde el inicio de la aplicación.

En cada ciclo se calcula la próxima ejecución a las 00:05.

Por ejemplo:

```text
Aplicación inicia: 18:30
        ↓
No ejecuta inmediatamente
        ↓
Espera hasta las 00:05
        ↓
Ejecuta verificación
        ↓
Espera hasta el próximo día a las 00:05
```

Esto evita que el horario de ejecución cambie cuando la aplicación se reinicia.

La hora utilizada corresponde a la hora local del servidor donde se ejecuta la aplicación.

---

# Manejo de errores del BackgroundService

El `BackgroundService` cuenta con manejo de excepciones generales.

Si la ejecución automática produce una excepción inesperada:

```text
Ejecutar proceso
      ↓
Excepción
      ↓
LogError
      ↓
BackgroundService continúa funcionando
      ↓
Próxima ejecución
```

Una falla en una ejecución no provoca que el servicio automático quede detenido permanentemente.

Además, el resultado de:

```csharp
VerificarEventosVencidosAsync()
```

se registra mediante `ILogger` cuando devuelve un `ResultadoOperacion` no exitoso.

---

# Registro de servicios

Los servicios se registran mediante `ServiceExtensions`.

El servicio de vencimiento se registra como `Scoped`:

```csharp
services.AddScoped<
    IVencimientoEventoService,
    VencimientoEventoService>();
```

El proceso automático se registra como Hosted Service:

```csharp
services.AddHostedService<
    VencimientoEventoBackgroundService>();
```

---

# Flujo completo

La arquitectura final queda:

```text
                    00:05
                      │
                      ▼
        VencimientoEventoBackgroundService
                      │
                      ▼
          IVencimientoEventoService
                      │
                      ▼
           VencimientoEventoService
                      │
             ┌────────┴────────┐
             │                 │
             ▼                 ▼
      Fecha del evento   Fin publicación
          vencida             vencido
             │                 │
             ▼                 ▼
       Motivo:             Motivo:
       FechaEvento         FinPublicacion
             │                 │
             └────────┬────────┘
                      ▼
             IEventoService
                      │
                      ▼
          ActualizarEstadoEvento
                      │
                      ▼
             Publicado → Vencido
                      │
                      ▼
       EnviarNotificacionEstadoEvento
                      │
                      ▼
                Organizador
```

---

# Resultado

Con esta funcionalidad, InffoEventos puede controlar automáticamente la vigencia de los eventos sin intervención administrativa.

Un evento publicado puede pasar automáticamente a `Vencido` cuando:

* su fecha de realización ya pasó;
* finalizó el período de publicación contratado;
* o `fechaFinPublicacion` es `null`, según la regla definida para el vencimiento.

El proceso se ejecuta diariamente a las **00:05**, registra los errores mediante `ILogger` y continúa procesando los demás eventos ante fallos individuales.
