# Integración de Georef para Provincias y Localidades

## Descripción

Se incorporó un servicio de georreferenciación basado en la API pública Georef de Argentina para obtener dinámicamente provincias y localidades durante la creación de eventos.

El objetivo es mejorar la experiencia de usuario evitando la carga manual de ubicaciones y facilitar futuras expansiones a otras regiones o países.

---

## Componentes Incorporados

### DTOs

Se agregaron DTOs para representar los datos obtenidos desde la API externa.

#### ProvinciaDTO

Representa una provincia.

```csharp
public class ProvinciaDTO
{
    public string nombre { get; set; } = string.Empty;
}
```

#### LocalidadDTO

Representa una localidad.

```csharp
public class LocalidadDTO
{
    public string nombre { get; set; } = string.Empty;
}
```

---

## Servicio de Georreferenciación

### Interfaz

```csharp
public interface IGeorefService
{
    Task<List<ProvinciaDTO>> ObtenerProvinciasAsync();

    Task<List<LocalidadDTO>> ObtenerLocalidadesAsync(
        string provincia);
}
```

### Implementación

La implementación utiliza `HttpClient` para consumir la API pública Georef.

Funciones disponibles:

* Obtener listado de provincias.
* Obtener localidades asociadas a una provincia.
* Cachear resultados para reducir llamadas repetidas.

---

## Registro de Dependencias

Se registró el servicio mediante inyección de dependencias:

```csharp
builder.Services.AddHttpClient<
    IGeorefService,
    GeorefService>();
```

---

## Controlador

Se agregó un endpoint para obtener localidades de manera asíncrona.

### ObtenerLocalidades

```csharp
[HttpGet]
public async Task<IActionResult> ObtenerLocalidades(
    string provincia)
```

Retorna un listado JSON de localidades correspondientes a la provincia seleccionada.

---

## Interfaz de Usuario

### Provincia

Se carga automáticamente al ingresar al formulario de creación de eventos.

```html
<select asp-for="provincia"
        asp-items="ViewBag.Provincias">
</select>
```

### Localidad

Se actualiza dinámicamente mediante JavaScript al cambiar la provincia seleccionada.

```html
<select asp-for="ciudad">
</select>
```

---

## Script Cliente

Archivo:

```text
wwwroot/js/locacion.js
```

Responsabilidades:

* Detectar cambios en el selector de provincia.
* Consultar localidades mediante AJAX.
* Actualizar el selector de localidades.
* Mejorar la experiencia de usuario evitando recargas de página.

---

## Beneficios

* Ubicaciones consistentes.
* Menor carga manual de datos.
* Mejor experiencia para organizadores.
* Preparación para futuras integraciones geográficas.
* Base para incorporar mapas y coordenadas geográficas.

---

## Futuras Mejoras

* Obtención automática de coordenadas.
* Integración con mapas interactivos.
* Soporte para múltiples países.
* Autocompletado de direcciones.
* Validación geográfica avanzada.
