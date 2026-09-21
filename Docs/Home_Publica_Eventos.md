# Home Pública de Eventos

## Descripción

Se incorpora la vista pública inicial de InffoEventos, permitiendo
mostrar a los visitantes los eventos disponibles para participar.

La página principal funciona como punto de entrada del sistema,
mostrando únicamente eventos que se encuentran publicados y disponibles
dentro de su período de publicación.

Además de visualizar los eventos, la página permite filtrarlos mediante
distintos criterios:

-   Tipo de evento.
-   Provincia.
-   Localidad.

Los filtros se ejecutan mediante solicitudes AJAX, actualizando
únicamente el listado de eventos sin recargar la página completa.

------------------------------------------------------------------------

## Objetivo

Brindar una experiencia pública donde los usuarios puedan:

-   Visualizar eventos publicados y disponibles.
-   Conocer información básica de cada evento.
-   Acceder al detalle completo del evento mediante una URL amigable.
-   Explorar la oferta de eventos publicados en la plataforma.
-   Filtrar eventos por tipo, provincia o localidad.
-   Recibir mensajes informativos cuando no existan eventos para el
    filtro seleccionado.

------------------------------------------------------------------------

## Arquitectura implementada

La funcionalidad sigue la separación de responsabilidades utilizada en
el proyecto:

-   **Controller:** recibe las solicitudes HTTP y devuelve la vista o
    vista parcial correspondiente.
-   **Service:** coordina la lógica de negocio, consulta los
    repositorios y construye el ViewModel.
-   **Repository:** obtiene los eventos publicados desde la base de
    datos.
-   **GeorefService:** obtiene las provincias y localidades mediante el
    servicio externo de georreferenciación.
-   **ViewModel:** transporta la información necesaria para la vista
    pública.
-   **JavaScript:** administra los cambios de filtros y actualiza el
    listado mediante AJAX.
-   **Partial View:** muestra el listado de eventos y los mensajes
    correspondientes.

------------------------------------------------------------------------

## ViewModel principal

La página utiliza el modelo `HomeIndexVM`.

Este ViewModel contiene la información necesaria para mostrar los
eventos y completar los filtros de la página principal.

``` csharp
public class HomeIndexVM
{
    public List<EventoCardVM> Eventos { get; set; } = new();

    public List<TipoEventoFiltroVM> TiposEvento { get; set; } = new();

    public List<ProvinciaDTO> Provincias { get; set; } = new();

    public List<LocalidadDTO> Localidades { get; set; } = new();

    public string MensajeEventos { get; set; } = string.Empty;

    public DateTime? Fecha { get; set; }
}
```

### Propiedades principales

  -----------------------------------------------------------------------
  Propiedad                           Descripción
  ----------------------------------- -----------------------------------
  `Eventos`                           Lista de eventos que se muestran en
                                      las tarjetas públicas.

  `TiposEvento`                       Tipos de eventos disponibles para
                                      el filtro, incluyendo la cantidad
                                      de eventos asociada.

  `Provincias`                        Provincias obtenidas mediante el
                                      servicio de georreferenciación.

  `Localidades`                       Lista de localidades disponible
                                      para el filtro de provincia.

  `MensajeEventos`                    Mensaje mostrado cuando no existen
                                      eventos para el criterio
                                      seleccionado.

  `Fecha`                             Propiedad disponible para futuros
                                      filtros relacionados con fechas.
  -----------------------------------------------------------------------

------------------------------------------------------------------------

## Obtención de eventos publicados

La lógica principal se encuentra en `HomeService`, mediante el método:

``` csharp
ObtenerEventosPublicadosAsync(
    int? idTipoEvento,
    string? provincia,
    string? localidad
)
```

El servicio obtiene las provincias y luego determina qué consulta debe
ejecutar según el filtro recibido.

### Prioridad de los filtros

La selección de la consulta se realiza en el siguiente orden:

1.  Si se especifica una localidad, se filtran los eventos por
    localidad.
2.  Si no hay localidad, pero se especifica una provincia, se filtran
    los eventos por provincia.
3.  Si no hay localidad ni provincia y no se especifica un tipo de
    evento, se obtienen todos los eventos publicados.
4.  Si solamente se especifica un tipo de evento, se obtienen los
    eventos publicados de esa categoría.

Cuando se especifican varios filtros, la localidad tiene prioridad sobre
la provincia y el tipo de evento.

> Actualmente, los filtros se procesan mediante una única condición de
> selección. Por este motivo, no se combinan simultáneamente el tipo de
> evento con la provincia o la localidad.

------------------------------------------------------------------------

## Consultas del repositorio

El repositorio utiliza una consulta base para obtener únicamente los
eventos publicados y disponibles según las condiciones definidas por el
sistema.

Todas las consultas incluyen:

-   `TipoEvento`.
-   `Ubicacion`.
-   Orden ascendente por `fechaEvento`.

### Todos los eventos publicados

``` csharp
public async Task<List<Evento>> ObtenerEventosPublicadosAsync()
{
    return await EventosPublicados()
        .Include(e => e.TipoEvento)
        .Include(e => e.Ubicacion)
        .OrderBy(e => e.fechaEvento)
        .ToListAsync();
}
```

### Eventos filtrados por tipo

``` csharp
public async Task<List<Evento>> ObtenerEventosPublicadosPorTipoAsync(
    int idTipoEvento)
{
    return await EventosPublicados()
        .Include(e => e.TipoEvento)
        .Include(e => e.Ubicacion)
        .Where(e => e.idTipoEvento == idTipoEvento)
        .OrderBy(e => e.fechaEvento)
        .ToListAsync();
}
```

### Eventos filtrados por provincia

``` csharp
public async Task<List<Evento>> ObtenerEventosPublicadosPorProvinciaAsync(
    string provincia)
{
    return await EventosPublicados()
        .Include(e => e.TipoEvento)
        .Include(e => e.Ubicacion)
        .Where(e => e.Ubicacion != null &&
                    e.Ubicacion.provincia == provincia)
        .OrderBy(e => e.fechaEvento)
        .ToListAsync();
}
```

### Eventos filtrados por localidad

``` csharp
public async Task<List<Evento>> ObtenerEventosPublicadosPorLocalidadAsync(
    string localidad)
{
    return await EventosPublicados()
        .Include(e => e.TipoEvento)
        .Include(e => e.Ubicacion)
        .Where(e => e.Ubicacion != null &&
                    e.Ubicacion.ciudad == localidad)
        .OrderBy(e => e.fechaEvento)
        .ToListAsync();
}
```

------------------------------------------------------------------------

## Tipos de evento y cantidades

La página obtiene los tipos de evento mediante:

``` csharp
ObtenerTiposEventoConCantidadAsync()
```

El resultado se asigna a la propiedad `TiposEvento` del `HomeIndexVM`.

El filtro muestra los tipos de evento junto con su cantidad de eventos.
La intención es mantener visibles todas las categorías, incluso aquellas
que no tienen eventos disponibles, evitando ocultar opciones y
permitiendo mostrar la variedad completa de tipos registrados.

La cantidad debe representar los eventos publicados, de acuerdo con la
lógica definida para los filtros públicos.

------------------------------------------------------------------------

## Mensajes cuando no existen eventos

Cuando la consulta no devuelve resultados, el servicio genera un mensaje
específico según el filtro aplicado.

### Sin filtro

``` text
Todavía no hay eventos publicados. Pronto encontrarás aquí los próximos eventos.
```

### Por localidad

``` text
Todavía no hay eventos publicados en {localidad}.
```

### Por provincia

``` text
Todavía no hay eventos publicados en {provincia}.
```

### Por tipo de evento

``` text
Todavía no hay eventos publicados de esta categoría.
```

Si la consulta devuelve eventos, la propiedad `MensajeEventos` se
establece como una cadena vacía.

El mensaje se envía al ViewModel y se muestra en la vista parcial del
listado de eventos.

------------------------------------------------------------------------

## Endpoint para filtrar eventos

El controlador expone el siguiente endpoint:

``` csharp
[HttpGet]
public async Task<IActionResult> Filtrar(
    int? idTipoEvento,
    string? provincia,
    string? localidad)
{
    var resultado =
        await _homeService.ObtenerEventosPublicadosAsync(
            idTipoEvento,
            provincia,
            localidad);

    if (resultado.Datos == null || !resultado.Exito)
    {
        ModelState.AddModelError(
            "",
            resultado.Mensaje!
        );

        return PartialView(
            "Home/_TablaEventos",
            new HomeIndexVM());
    }

    return PartialView(
        "Home/_TablaEventos",
        resultado.Datos);
}
```

### Parámetros

  -----------------------------------------------------------------------
  Parámetro               Tipo                    Descripción
  ----------------------- ----------------------- -----------------------
  `idTipoEvento`          `int?`                  Identificador del tipo
                                                  de evento seleccionado.

  `provincia`             `string?`               Nombre de la provincia
                                                  seleccionada.

  `localidad`             `string?`               Nombre de la localidad
                                                  seleccionada.
  -----------------------------------------------------------------------

El endpoint devuelve la vista parcial `Home/_TablaEventos`, que
reemplaza el contenido actual del listado en la página.

------------------------------------------------------------------------

## Endpoint para obtener localidades

Para cargar las localidades correspondientes a una provincia, se utiliza
el endpoint:

``` csharp
[HttpGet]
public async Task<IActionResult> ObtenerLocalidades(
    string provincia)
{
    if (string.IsNullOrWhiteSpace(provincia))
    {
        return BadRequest();
    }

    var localidades =
        await _georefService.ObtenerLocalidadesAsync(provincia);

    return Json(localidades);
}
```

### Funcionamiento

1.  El usuario selecciona una provincia.
2.  JavaScript consulta el endpoint `ObtenerLocalidades`.
3.  El servicio de georreferenciación obtiene las localidades
    correspondientes.
4.  Las localidades se cargan en el selector de localidad.
5.  El selector queda habilitado para que el usuario pueda elegir una
    localidad.

Si no se informa una provincia, el endpoint devuelve una respuesta
`BadRequest`.

------------------------------------------------------------------------

## Funcionamiento de los filtros mediante JavaScript

El archivo JavaScript administra los filtros desde el evento
`DOMContentLoaded`.

La función principal es:

``` javascript
filtrarEventos(parametro, valor, mensajeError)
```

Esta función:

1.  Construye la URL del endpoint.
2.  Ejecuta una solicitud `fetch`.
3.  Comprueba si la respuesta fue correcta.
4.  Obtiene el HTML de la vista parcial.
5.  Reemplaza el contenido del elemento `#tablaEventos`.
6.  Devuelve `true` si encuentra tarjetas de eventos en el HTML.
7.  Muestra un mensaje de error si la solicitud falla.

Cuando el valor del filtro es una cadena vacía, se consulta:

``` text
/Home/Filtrar
```

Cuando existe un valor, se agrega el parámetro correspondiente:

``` text
/Home/Filtrar?parametro=valor
```

------------------------------------------------------------------------

## Filtro por tipo de evento

El selector `#filtroTipoEvento` escucha el evento `change`.

Al cambiar la categoría:

1.  Se limpian los demás filtros.
2.  Se realiza una solicitud al endpoint `Filtrar`.
3.  Se envía el parámetro `idTipoEvento`.
4.  Se actualiza el listado de eventos.

Ejemplo de solicitud:

``` text
/Home/Filtrar?idTipoEvento=1
```

------------------------------------------------------------------------

## Filtro por provincia

El selector `#filtroProvincia` escucha el evento `change`.

Al cambiar la provincia:

1.  Se limpian los demás filtros.
2.  Se filtran los eventos por provincia.
3.  Se comprueba si existen resultados.
4.  Si existen eventos, se cargan las localidades.
5.  Si no existen eventos, el selector de localidad se deshabilita y
    muestra un mensaje informativo.

Ejemplo de solicitud:

``` text
/Home/Filtrar?provincia=San%20Luis
```

La carga de localidades depende de que la provincia seleccionada tenga
eventos disponibles.

------------------------------------------------------------------------

## Filtro por localidad

El selector `#filtroLocalidad` escucha el evento `change`.

Al seleccionar una localidad:

1.  Se limpian los demás filtros.
2.  Se realiza una solicitud al endpoint `Filtrar`.
3.  Se envía el parámetro `localidad`.
4.  Se actualiza el listado de eventos.

Ejemplo de solicitud:

``` text
/Home/Filtrar?localidad=San%20Luis
```

------------------------------------------------------------------------

## Limpieza de filtros

La función:

``` javascript
limpiarSeleccionesMenosActual(filtro)
```

permite mantener un único filtro activo.

Su comportamiento es:

-   Si el filtro actual no es el tipo de evento, se limpia el tipo.
-   Si el filtro actual no es la provincia, se limpia la provincia.
-   Si el filtro actual no es la localidad, se limpia la localidad.

De esta manera, al seleccionar un criterio, los demás selectores vuelven
a su valor predeterminado.

------------------------------------------------------------------------

## Carga dinámica de localidades

La función:

``` javascript
cargarLocalidades(provincia)
```

se encarga de cargar las localidades relacionadas con la provincia
seleccionada.

### Comportamiento

-   Si no se selecciona una provincia:
    -   Se deshabilita el selector de localidad.
    -   Se muestra la opción `Seleccione una provincia`.
-   Si la solicitud se ejecuta correctamente:
    -   Se habilita el selector.
    -   Se agrega la opción `Todas`.
    -   Se agregan las localidades recibidas desde el endpoint.
-   Si ocurre un error:
    -   Se deshabilita el selector.
    -   Se muestra la opción `No se pudieron cargar las localidades`.

------------------------------------------------------------------------

## Actualización parcial de la página

El listado de eventos se actualiza mediante la vista parcial:

``` text
Home/_TablaEventos
```

Esto permite que el usuario cambie los filtros sin recargar toda la
página.

El elemento HTML actualizado es:

``` html
<div id="tablaEventos">
    ...
</div>
```

La respuesta HTML del servidor reemplaza el contenido de este elemento
mediante:

``` javascript
tablaEventos.innerHTML = html;
```

------------------------------------------------------------------------

## Flujo general de funcionamiento

### Carga inicial

1.  El visitante accede a la página principal.
2.  El controlador solicita los datos al `HomeService`.
3.  El servicio obtiene eventos publicados, tipos de evento y
    provincias.
4.  Se construye el `HomeIndexVM`.
5.  La vista muestra los eventos y los filtros disponibles.

### Filtrado por tipo, provincia o localidad

1.  El usuario modifica un selector.
2.  JavaScript limpia los filtros que no corresponden.
3.  Se realiza una solicitud AJAX al endpoint `Filtrar`.
4.  El controlador llama al `HomeService`.
5.  El servicio selecciona el método del repositorio correspondiente.
6.  El repositorio obtiene los eventos publicados.
7.  El servicio construye nuevamente el ViewModel.
8.  El controlador devuelve la vista parcial.
9.  JavaScript reemplaza el listado de eventos.

### Selección de provincia y carga de localidades

1.  El usuario selecciona una provincia.
2.  Se filtran los eventos por provincia.
3.  Se verifica si la respuesta contiene tarjetas de eventos.
4.  Si existen resultados, se consultan las localidades.
5.  Las localidades se agregan dinámicamente al selector.
6.  El usuario puede seleccionar una localidad y aplicar el filtro.

------------------------------------------------------------------------

## Consideraciones técnicas

-   Los filtros públicos trabajan únicamente con eventos publicados y
    disponibles.
-   Se utilizan parámetros anulables para permitir que los filtros sean
    opcionales.
-   Se emplean DTOs y ViewModels para evitar exponer directamente las
    entidades en la vista.
-   Las consultas incluyen las relaciones necesarias para mostrar el
    tipo de evento y la ubicación.
-   Los resultados se ordenan por fecha ascendente.
-   El listado se actualiza mediante vistas parciales y AJAX.
-   La carga de localidades se realiza únicamente después de seleccionar
    una provincia con eventos disponibles.
-   Los errores de las solicitudes AJAX se muestran mediante un mensaje
    visual dentro del listado.
-   La funcionalidad utiliza el servicio externo de georreferenciación
    para obtener provincias y localidades.

------------------------------------------------------------------------

## Archivos involucrados

Los nombres exactos pueden variar según la organización actual del
proyecto, pero la funcionalidad se distribuye en los siguientes
componentes:

``` text
Controllers/
└── HomeController.cs

Services/
├── HomeService.cs
└── GeorefService.cs

Services/Interfaces/
├── IHomeService.cs
└── IGeorefService.cs

Repositories/
└── EventoRepository.cs

Repositories/Interfaces/
└── IEventoRepository.cs

ViewModels/
└── HomeIndexVM.cs

Views/Home/
├── Index.cshtml
└── _TablaEventos.cshtml

wwwroot/js/Home/
└── filtrarEventos.js
```

------------------------------------------------------------------------

## Resultado

La página principal de InffoEventos permite consultar y explorar eventos
públicos de forma dinámica. La incorporación de filtros por tipo de
evento, provincia y localidad mejora la navegación del visitante y
permite localizar eventos según diferentes criterios, manteniendo la
separación de responsabilidades entre controlador, servicio,
repositorio, ViewModel y JavaScript.
