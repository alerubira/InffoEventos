# API de Promociones

## Descripción

Se incorporó una API destinada exclusivamente a operaciones asíncronas (AJAX) relacionadas con promociones.

El objetivo es desacoplar la lógica de cálculo del proceso de pago y permitir su reutilización desde distintos módulos del sistema.

Actualmente la API permite validar un código promocional y obtener el importe final luego de aplicar el descuento correspondiente.

---

# Arquitectura

```
Controllers
│
├── PromocionController          (Administración de promociones)
│
└── Api
    └── PromocionController      (Endpoints AJAX)
```

La separación permite distinguir claramente:

- Controladores MVC para vistas.
- Controladores API para operaciones asíncronas.

---

# Configuración

La aplicación utiliza Attribute Routing.

Program.cs

```csharp
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

---

# Endpoint

## BuscarPromocionAplicada

**POST**

```
/Api/Promocion/BuscarPromocionAplicada
```

### Request

```json
{
    "codigo": "PROMO20",
    "importeOriginal": 25000.00
}
```

### DTO

```csharp
public class BuscarPromocionDTO
{
    public string Codigo { get; set; }

    public decimal ImporteOriginal { get; set; }
}
```

---

## Respuesta exitosa

```json
{
    "exito": true,
    "idPromocion": 3,
    "porcentajeDescuento": 20,
    "importeOriginal": 25000,
    "importeDescuento": 5000,
    "importeFinal": 20000
}
```

---

## Respuesta con error

```json
{
    "exito": false,
    "mensaje": "El código ingresado no es válido."
}
```

---

# Flujo de funcionamiento

1. El usuario selecciona un tipo de pago.
2. Se obtiene el importe original.
3. El usuario ingresa un código promocional.
4. JavaScript realiza una solicitud POST mediante Fetch.
5. La API valida el código.
6. El servicio calcula el descuento aplicable.
7. La API devuelve los importes calculados.
8. La interfaz actualiza automáticamente el resumen del pago.

---

# Beneficios

- Reutilización de la lógica desde distintos módulos.
- Desacoplamiento entre interfaz y reglas de negocio.
- Menor duplicación de código.
- Cálculos centralizados en el servidor.
- Facilita la incorporación de nuevos consumidores (sitio web, aplicaciones móviles o futuras integraciones).