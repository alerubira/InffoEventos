# Módulo de Denuncias --- InffoEventos

## 1. Descripción general

El módulo de **Denuncias** permite que un visitante pueda denunciar un
evento publicado en InffoEventos.

La creación de una denuncia es pública y no requiere que el usuario
tenga una cuenta iniciada. Sin embargo, antes de guardar la denuncia se
verifica que el email informado exista y que el usuario tenga acceso al
código de verificación enviado por correo.

La administración de las denuncias está restringida a usuarios con la
política:

``` csharp
[Authorize(Policy = "Administrador")]
```

El módulo permite:

-   Consultar todas las denuncias desde el área administrativa.
-   Consultar el detalle de una denuncia.
-   Marcar una denuncia como inactiva.
-   Iniciar una denuncia desde la página pública de un evento.
-   Seleccionar un tipo de denuncia.
-   Informar una descripción opcional.
-   Verificar el email del denunciante mediante un código.
-   Crear la denuncia únicamente después de verificar correctamente el
    código.

------------------------------------------------------------------------

# 2. Arquitectura del módulo

El flujo utiliza la separación de responsabilidades utilizada en
InffoEventos:

``` text
Vista
  ↓
DenunciaController
  ↓
IDenunciaService
  ↓
DenunciaService
  ↓
IDenunciaRepository
  ↓
DenunciaRepository
  ↓
Entity Framework Core
  ↓
MySQL
```

Para la creación pública también participan:

``` text
DenunciaController
       ↓
IEmailVerificationService
       ↓
Generación y envío del código
       ↓
Session
       ↓
ConfirmarCodigo
       ↓
DenunciaService
```

------------------------------------------------------------------------

# 3. Modelo Denuncia

La entidad principal es `Denuncia`.

Está asociada a:

-   Un evento.
-   Un tipo de denuncia.
-   El email de la persona que realiza la denuncia.

También almacena la descripción, fecha y estado de actividad.

Conceptualmente:

``` text
Denuncia
├── idDenuncia
├── idEvento
├── idTipoDenuncia
├── emailDenunciante
├── descripcion
├── fecha
└── activa
```

Además posee las relaciones:

``` csharp
public TipoDenuncia? TipoDenuncia { get; set; }

public Evento? Evento { get; set; }
```

Estas relaciones permiten acceder al tipo de denuncia y al evento
asociado.

------------------------------------------------------------------------

# 4. TipoDenuncia

`TipoDenuncia` representa los motivos disponibles para denunciar un
evento.

La entidad utiliza la tabla:

``` text
tipo_denuncia
```

Sus propiedades principales son:

``` text
idTipoDenuncia
nombre
```

El nombre tiene una longitud máxima de 50 caracteres.

Los tipos son obtenidos mediante `ITipoDenunciaService` y enviados al
`CrearDenunciaVM` para construir el `<select>` del formulario público.

------------------------------------------------------------------------

# 5. ViewModel CrearDenunciaVM

El formulario público no utiliza directamente la entidad `Denuncia`.

Utiliza:

``` csharp
CrearDenunciaVM
```

Esto permite separar los datos que recibe el formulario de los datos
internos de la entidad.

El ViewModel contiene:

``` text
idEvento
idTipoDenuncia
emailDenunciante
descripcion
nombreEvento
TiposDenuncia
```

## 5.1. Datos enviados por el usuario

Los siguientes datos forman parte del formulario:

-   `idTipoDenuncia`
-   `emailDenunciante`
-   `descripcion`

El `idEvento` se conserva como dato oculto para saber qué evento está
siendo denunciado.

## 5.2. Datos utilizados para la presentación

`nombreEvento` se utiliza para mostrar al usuario qué evento está
denunciando.

`TiposDenuncia` contiene la lista utilizada para generar el selector de
motivos.

La lista no se persiste como parte de la denuncia.

------------------------------------------------------------------------

# 6. ViewModel ConfirmarCodigoVM

La segunda etapa del proceso utiliza:

``` csharp
ConfirmarCodigoVM
```

Contiene:

``` text
Email
Codigo
```

El email identifica al destinatario que inició el proceso.

El código corresponde al código de seis dígitos recibido por correo.

Este ViewModel solamente se utiliza para la etapa de verificación.

------------------------------------------------------------------------

# 7. DenunciaController

El controlador tiene:

``` csharp
[Authorize(Policy = "Administrador")]
public class DenunciaController : Controller
```

Por defecto, sus acciones requieren autorización de administrador.

Sin embargo, las acciones relacionadas con la creación pública y la
verificación del email utilizan:

``` csharp
[AllowAnonymous]
```

Esto permite que un visitante sin autenticarse pueda realizar una
denuncia.

Las acciones administrativas son:

``` text
Index
Get
Edit
```

Las acciones públicas son:

``` text
Create GET
Create POST
ConfirmarCodigo GET
ConfirmarCodigo POST
```

------------------------------------------------------------------------

# 8. Dependencias del Controller

`DenunciaController` recibe:

``` csharp
IDenunciaService
IEventoService
ITipoDenunciaService
IEmailVerificationService
```

Cada dependencia tiene una responsabilidad concreta.

## IDenunciaService

Gestiona las operaciones de denuncias:

-   Obtener denuncias.
-   Obtener una denuncia por ID.
-   Crear una denuncia.
-   Marcar una denuncia como inactiva.

## IEventoService

Se utiliza durante la creación para comprobar que el evento existe y
obtener su información.

También permite obtener el nombre del evento para mostrarlo en el
formulario.

## ITipoDenunciaService

Obtiene los tipos de denuncia disponibles para llenar el selector del
formulario.

## IEmailVerificationService

Se utiliza para:

-   Generar el código.
-   Enviar el código por email.
-   Validar el código introducido.

La implementación de la verificación por email pertenece al mecanismo
general de verificación utilizado por el proyecto y no es específica de
las denuncias.

------------------------------------------------------------------------

# 9. Flujo administrativo

## 9.1. Index

La acción:

``` csharp
[HttpGet]
public async Task<IActionResult> Index()
```

obtiene todas las denuncias mediante:

``` csharp
_denunciaService.ObtenerDenuncias()
```

Si la operación es exitosa:

``` text
DenunciaService
      ↓
Repository
      ↓
Lista de Denuncia
      ↓
View
```

La vista muestra:

-   ID.
-   Evento.
-   Tipo de denuncia.
-   Fecha.
-   Email del denunciante.
-   Estado.
-   Acceso al detalle.

La vista también muestra mensajes almacenados en `TempData`.

------------------------------------------------------------------------

# 10. Carga de relaciones en el Repository

El listado utiliza:

``` csharp
.Include(d => d.TipoDenuncia)
.Include(d => d.Evento)
    .ThenInclude(e => e!.Usuario)
```

Esto permite que la vista tenga disponibles:

``` text
Denuncia.TipoDenuncia.nombre
Denuncia.Evento.titulo
Denuncia.Evento.Usuario.email
```

El detalle de una denuncia utiliza la misma estrategia.

Esto evita que la vista reciba una denuncia sin sus relaciones
necesarias.

------------------------------------------------------------------------

# 11. Get --- detalle de una denuncia

La acción:

``` csharp
[HttpGet]
public async Task<IActionResult> Get(int idDenuncia)
```

obtiene una denuncia específica.

Si existe:

``` csharp
return View(denuncia.Datos);
```

La vista recibe una entidad `Denuncia`.

Si ocurre un error:

``` csharp
TempData["Error"] = denuncia.Mensaje;
return RedirectToAction(nameof(Index));
```

## Motivo del Redirect

La vista `Get.cshtml` necesita un modelo `Denuncia`.

Por lo tanto, no conviene ejecutar:

``` csharp
return View();
```

cuando no existe el modelo.

En su lugar se vuelve al listado y se utiliza `TempData` para informar
el error.

El flujo es:

``` text
Get
 ↓
Error
 ↓
TempData["Error"]
 ↓
Redirect Index
 ↓
Index muestra mensaje
```

------------------------------------------------------------------------

# 12. Edit --- desactivar una denuncia

La acción:

``` csharp
[HttpPost]
public async Task<IActionResult> Edit(int idDenuncia)
```

no elimina físicamente la denuncia.

Busca la denuncia y cambia:

``` csharp
denunciaExistente.activa = false;
```

Por lo tanto, se utiliza una eliminación lógica o desactivación.

La información permanece en la base de datos.

Esto permite conservar el historial de denuncias.

Si la operación es correcta:

``` csharp
TempData["Exito"] = "Denuncia actualizada correctamente.";
```

Luego se redirige al listado.

Si falla:

``` csharp
TempData["Error"] = ...
```

y también se vuelve al listado.

------------------------------------------------------------------------

# 13. Flujo público de creación

La creación pública se divide en dos etapas:

``` text
1. Crear denuncia
       ↓
2. Verificar email
       ↓
3. Guardar denuncia
```

Esto evita guardar inmediatamente una denuncia asociada a un email que
no pudo ser verificado.

------------------------------------------------------------------------

# 14. Create GET

La acción:

``` csharp
[HttpGet]
[AllowAnonymous]
public async Task<IActionResult> Create(int idEvento)
```

recibe el ID del evento que el visitante desea denunciar.

Primero obtiene el evento:

``` csharp
_eventosService.ObtenerEventoCompleto(idEvento)
```

Esto permite comprobar que el evento existe y obtener:

``` text
nombre del evento
```

Después obtiene los tipos de denuncia:

``` csharp
_TipoDenunciaService.ObtenerTiposDenuncia()
```

Finalmente construye:

``` csharp
CrearDenunciaVM
```

con:

``` text
idEvento
nombreEvento
TiposDenuncia
```

El resultado se envía a la vista.

------------------------------------------------------------------------

# 15. Formulario de denuncia

La vista:

``` text
Views/Denuncia/Create.cshtml
```

utiliza:

``` csharp
@model InffoEventos.ViewModels.CrearDenunciaVM
```

El formulario permite:

-   Mostrar el evento denunciado.
-   Seleccionar el motivo.
-   Informar el email.
-   Informar una descripción opcional.
-   Cancelar.
-   Iniciar el proceso de denuncia.

El evento y su nombre se conservan mediante campos ocultos:

``` html
<input asp-for="idEvento" type="hidden" />
<input asp-for="nombreEvento" type="hidden" />
```

El selector utiliza:

``` csharp
Model.TiposDenuncia
```

para generar las opciones.

------------------------------------------------------------------------

# 16. Validaciones del formulario

El ViewModel utiliza DataAnnotations.

El email es obligatorio:

``` csharp
[Required]
```

Debe tener formato válido:

``` csharp
[EmailAddress]
```

Tiene un máximo de 150 caracteres:

``` csharp
[StringLength(150)]
```

La descripción puede ser nula y tiene un máximo de 150 caracteres.

El tipo de denuncia es obligatorio.

Si el modelo no es válido:

``` csharp
if (!ModelState.IsValid)
    return View(vModel);
```

La vista conserva los datos introducidos y muestra los errores mediante
los helpers de validación.

------------------------------------------------------------------------

# 17. Create POST

La acción:

``` csharp
[HttpPost]
[AllowAnonymous]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(CrearDenunciaVM vModel)
```

recibe el formulario.

Primero valida:

``` csharp
ModelState.IsValid
```

Si hay errores, vuelve a la vista.

Si la validación es correcta, guarda temporalmente el ViewModel en
Session:

``` csharp
HttpContext.Session.SetObjectAsJson(
    "DenunciaPendiente",
    vModel
);
```

La clave utilizada es:

``` text
DenunciaPendiente
```

------------------------------------------------------------------------

# 18. ¿Por qué se utiliza Session?

La denuncia todavía no se guarda.

Primero hay que verificar el email.

Por eso los datos del formulario deben mantenerse disponibles mientras
el usuario introduce el código.

El flujo es:

``` text
CrearDenunciaVM
       ↓
Session
"DenunciaPendiente"
       ↓
Enviar código
       ↓
Confirmar código
       ↓
Recuperar CrearDenunciaVM
       ↓
Crear Denuncia
```

La Session evita tener que colocar todos los datos de la denuncia en la
URL o enviarlos nuevamente desde el formulario de confirmación.

------------------------------------------------------------------------

# 19. Generación del código

Después de guardar temporalmente la denuncia:

``` csharp
await _emailVerificationService
    .GenerarCodigo(vModel.emailDenunciante);
```

El mecanismo general de verificación del proyecto:

1.  Genera un código.
2.  Envía el código por email.
3.  Guarda el código de forma segura/hasheada.
4.  Permite posteriormente validar el código.

Este mecanismo es compartido con otros procesos del sistema, por lo que
no se implementa una lógica específica de almacenamiento del código
dentro de `DenunciaController`.

------------------------------------------------------------------------

# 20. Error al generar el código

Si el servicio de verificación falla:

``` csharp
if (!resultado.Exito)
{
    ModelState.AddModelError(
        "",
        resultado.Mensaje!
    );

    return View(vModel);
}
```

El error se agrega como error general de `ModelState`.

La vista de creación captura estos errores y los muestra como un mensaje
de Bootstrap.

Es importante devolver:

``` csharp
return View(vModel);
```

y no:

``` csharp
return View();
```

porque la vista necesita el ViewModel para reconstruir el formulario y
el selector de tipos de denuncia.

------------------------------------------------------------------------

# 21. Redirección a ConfirmarCodigo

Si el código fue generado correctamente:

``` csharp
return RedirectToAction(
    nameof(ConfirmarCodigo),
    new { email = vModel.emailDenunciante }
);
```

El email se utiliza únicamente para identificar el proceso de
verificación.

El ViewModel completo de la denuncia continúa almacenado en Session.

------------------------------------------------------------------------

# 22. ConfirmarCodigo GET

La acción:

``` csharp
[HttpGet]
[AllowAnonymous]
public IActionResult ConfirmarCodigo(string email)
```

construye:

``` csharp
ConfirmarCodigoVM
```

utilizando el email recibido.

La vista muestra:

``` text
Para realizar la denuncia debemos verificar que existe su Email.

Hemos enviado un código de 6 dígitos a:
usuario@email.com
```

------------------------------------------------------------------------

# 23. Vista ConfirmarCodigo

La vista contiene:

-   Email oculto.
-   Input para código.
-   Botón Confirmar.
-   Botón Cancelar.
-   Opción para reenviar el código.
-   Validaciones.

El input utiliza:

``` html
maxlength="6"
autocomplete="one-time-code"
```

para facilitar la introducción del código de seis dígitos.

También utiliza:

``` html
@Html.AntiForgeryToken()
```

en el formulario POST.

------------------------------------------------------------------------

# 24. ConfirmarCodigo POST

La acción:

``` csharp
[HttpPost]
[AllowAnonymous]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ConfirmarCodigo(
    ConfirmarCodigoVM model)
```

realiza el proceso final.

El flujo está dividido en cinco etapas.

------------------------------------------------------------------------

# 25. Etapa 1 --- Validar código

Se llama:

``` csharp
_emailVerificationService.ValidarCodigo(
    model.Email,
    model.Codigo
);
```

Si el código no es válido:

``` csharp
ModelState.AddModelError(
    "",
    validacion.Mensaje!
);

return View(model);
```

El usuario permanece en la pantalla de confirmación.

------------------------------------------------------------------------

# 26. Etapa 2 --- Recuperar la denuncia pendiente

Después de validar correctamente el código se recupera:

``` csharp
HttpContext.Session.GetObjectFromJson<CrearDenunciaVM>(
    "DenunciaPendiente"
);
```

Si no existe el objeto:

``` csharp
if (denuncia == null)
```

se considera que la sesión expiró o que el proceso perdió su información
temporal.

En ese caso:

``` csharp
TempData["Error"] =
    Constants.MensajesSistema.SesionExpirada;

return RedirectToAction("Index", "Home");
```

------------------------------------------------------------------------

# 27. Etapa 3 --- Crear la denuncia

Una vez recuperado el ViewModel:

``` csharp
await _denunciaService.CrearDenuncia(denuncia);
```

El Service transforma el ViewModel en la entidad `Denuncia`.

La creación incluye:

``` text
idEvento
idTipoDenuncia
emailDenunciante
descripcion
fecha
activa
```

La fecha se genera en el servidor:

``` csharp
fecha = DateTime.Now
```

y una denuncia nueva se crea como activa:

``` csharp
activa = true
```

------------------------------------------------------------------------

# 28. Etapa 4 --- Limpiar Session

Después de guardar correctamente:

``` csharp
HttpContext.Session.Remove("DenunciaPendiente");
```

Esto es importante para evitar que los datos de una denuncia anterior
permanezcan disponibles en Session.

El proceso queda finalizado.

------------------------------------------------------------------------

# 29. Etapa 5 --- Resultado final

Después de crear la denuncia:

``` csharp
TempData["Exito"] =
    "Denuncia creada exitosamente.";

return RedirectToAction("Index", "Home");
```

El usuario vuelve al inicio y puede visualizar el mensaje de éxito.

El uso de `TempData` permite transportar el mensaje durante la
redirección.

------------------------------------------------------------------------

# 30. DenunciaService

`DenunciaService` contiene la lógica de negocio del módulo.

Depende de:

``` csharp
IDenunciaRepository
```

No accede directamente al `DbContext`.

Esto mantiene separadas las responsabilidades:

``` text
Controller
  ↓
Service
  ↓
Repository
```

------------------------------------------------------------------------

# 31. ObtenerDenuncias

El método:

``` csharp
ObtenerDenuncias()
```

consulta el Repository.

Si no existen denuncias:

``` csharp
ResultadoOperacion.Fail(
    MensajesSistema.ObjetoNoEncontrado
)
```

Si existen:

``` csharp
ResultadoOperacion.Ok(denuncias)
```

------------------------------------------------------------------------

# 32. ObtenerDenunciaPorId

El método:

``` csharp
ObtenerDenunciaPorId(int id)
```

obtiene una denuncia específica.

Si no existe devuelve:

``` csharp
ResultadoOperacion.Fail(
    MensajesSistema.ObjetoNoEncontrado
)
```

En caso exitoso devuelve la denuncia.

------------------------------------------------------------------------

# 33. EditarDenuncia

La edición no elimina la denuncia.

Primero se obtiene:

``` csharp
denunciaExistente
```

Después:

``` csharp
denunciaExistente.activa = false;
```

Finalmente se utiliza el Repository para actualizarla.

Esto representa una baja lógica.

------------------------------------------------------------------------

# 34. CrearDenuncia

El método:

``` csharp
CrearDenuncia(CrearDenunciaVM ViewModel)
```

transforma el ViewModel en una entidad:

``` csharp
var denuncia = new Denuncia
{
    idEvento = ViewModel.idEvento,
    idTipoDenuncia = ViewModel.idTipoDenuncia,
    emailDenunciante = ViewModel.emailDenunciante,
    descripcion = ViewModel.descripcion,
    fecha = DateTime.Now,
    activa = true
};
```

El Service es responsable de completar los datos internos:

``` text
fecha
activa
```

El usuario no controla estos valores desde el formulario.

Luego la entidad se envía al Repository.

------------------------------------------------------------------------

# 35. DenunciaRepository

El Repository utiliza:

``` csharp
AppDbContext
```

para interactuar con Entity Framework Core.

Su responsabilidad es realizar las operaciones de persistencia.

------------------------------------------------------------------------

# 36. ObtenerDenuncias en Repository

Utiliza:

``` csharp
.Include(d => d.TipoDenuncia)
.Include(d => d.Evento)
    .ThenInclude(e => e!.Usuario)
```

Esto carga las relaciones necesarias para las vistas administrativas.

La consulta termina con:

``` csharp
.ToListAsync()
```

------------------------------------------------------------------------

# 37. ObtenerDenunciaPorId en Repository

Utiliza las mismas relaciones:

``` csharp
.Include(d => d.TipoDenuncia)
.Include(d => d.Evento)
    .ThenInclude(e => e!.Usuario)
```

y busca mediante:

``` csharp
.FirstOrDefaultAsync(
    e => e.idDenuncia == id
)
```

Esto permite mostrar en el detalle:

-   Nombre del evento.
-   Email del organizador.
-   Tipo de denuncia.
-   Datos propios de la denuncia.

------------------------------------------------------------------------

# 38. CrearDenuncia en Repository

El Repository recibe una entidad `Denuncia`.

Actualmente construye una nueva entidad antes de insertarla:

``` csharp
var denuncia = new Denuncia
{
    idEvento = model.idEvento,
    idTipoDenuncia = model.idTipoDenuncia,
    emailDenunciante = model.emailDenunciante,
    descripcion = model.descripcion,
    fecha = DateTime.Now,
    activa = true
};
```

Después:

``` csharp
_context.Denuncia.Add(denuncia);
await _context.SaveChangesAsync();
```

La entidad persistida se devuelve al Service.

------------------------------------------------------------------------

# 39. EditarDenuncia en Repository

Para la desactivación se utiliza:

``` csharp
_context.Denuncia.Update(model);
await _context.SaveChangesAsync();
```

El Repository no decide si una denuncia debe desactivarse.

Esa decisión pertenece al Service.

------------------------------------------------------------------------

# 40. Manejo de estados

La denuncia utiliza:

``` text
activa = true
```

para una denuncia activa.

Cuando un administrador la gestiona:

``` text
activa = false
```

La denuncia permanece almacenada.

Por lo tanto:

``` text
Activa
  ↓
Administrador revisa
  ↓
Marcar como inactiva
  ↓
Inactiva
```

------------------------------------------------------------------------

# 41. Manejo de errores

El módulo utiliza tres mecanismos principales.

## ModelState

Se utiliza para:

-   Errores de validación.
-   Errores que deben permanecer en la misma vista.
-   Mensajes generales asociados al formulario.

Ejemplo:

``` csharp
ModelState.AddModelError(
    "",
    resultado.Mensaje!
);
```

## TempData

Se utiliza cuando se realiza una redirección.

Ejemplos:

``` csharp
TempData["Error"] = "...";
```

y:

``` csharp
TempData["Exito"] = "...";
```

Es especialmente útil para:

``` text
POST
 ↓
Redirect
 ↓
Index
```

## ResultadoOperacion

Los Services utilizan:

``` text
ResultadoOperacion
ResultadoOperacion<T>
```

para informar:

-   éxito.
-   mensaje.
-   datos.

Esto evita depender de excepciones para controlar resultados normales de
negocio.

------------------------------------------------------------------------

# 42. Autorización

El Controller está protegido por:

``` csharp
[Authorize(Policy = "Administrador")]
```

Esto significa que las operaciones administrativas solamente están
disponibles para administradores.

Las acciones públicas utilizan:

``` csharp
[AllowAnonymous]
```

Estas son:

``` text
Create GET
Create POST
ConfirmarCodigo GET
ConfirmarCodigo POST
```

La combinación permite tener administración protegida y creación pública
dentro del mismo Controller.

------------------------------------------------------------------------

# 43. Protección CSRF

Los POST públicos utilizan:

``` csharp
[ValidateAntiForgeryToken]
```

y las vistas incluyen:

``` csharp
@Html.AntiForgeryToken()
```

Esto protege los formularios contra solicitudes Cross-Site Request
Forgery.

Se aplica tanto al formulario de creación como al de confirmación del
código.

------------------------------------------------------------------------

# 44. Flujo completo de usuario

El flujo completo para denunciar un evento es:

``` text
Usuario visita evento
        ↓
Página pública del evento
        ↓
"Denunciar evento"
        ↓
Denuncia/Create?idEvento=X
        ↓
Se obtiene el evento
        ↓
Se obtienen los tipos de denuncia
        ↓
Se muestra CrearDenunciaVM
        ↓
Usuario selecciona motivo
        ↓
Usuario informa email
        ↓
Usuario agrega descripción opcional
        ↓
POST Create
        ↓
Validación ModelState
        ↓
Guardar CrearDenunciaVM en Session
        ↓
Generar código
        ↓
Enviar código al email
        ↓
Redirect ConfirmarCodigo
        ↓
Usuario introduce código
        ↓
POST ConfirmarCodigo
        ↓
Validar código
        ↓
Recuperar DenunciaPendiente de Session
        ↓
DenunciaService.CrearDenuncia()
        ↓
DenunciaRepository.CrearDenuncia()
        ↓
Guardar en MySQL
        ↓
Eliminar DenunciaPendiente de Session
        ↓
TempData["Exito"]
        ↓
Redirect Home/Index
```

------------------------------------------------------------------------

# 45. Flujo administrativo

Para un administrador:

``` text
Denuncia/Index
      ↓
ObtenerDenuncias()
      ↓
Lista de denuncias
      ↓
Seleccionar denuncia
      ↓
Denuncia/Get
      ↓
ObtenerDenunciaPorId()
      ↓
Detalle
      ↓
Marcar como inactiva
      ↓
POST Denuncia/Edit
      ↓
activa = false
      ↓
Redirect Denuncia/Index
      ↓
TempData["Exito"]
```

------------------------------------------------------------------------

# 46. Estructura de vistas

Las vistas relacionadas con el módulo son:

``` text
Views/
└── Denuncia/
    ├── Index.cshtml
    ├── Get.cshtml
    ├── Create.cshtml
    └── ConfirmarCodigo.cshtml
```

## Index.cshtml

Vista administrativa con:

-   Listado de denuncias.
-   Evento denunciado.
-   Tipo.
-   Fecha.
-   Email.
-   Estado.
-   Acceso al detalle.
-   Mensajes de éxito/error.

## Get.cshtml

Vista administrativa del detalle.

Muestra:

-   ID.
-   Fecha.
-   Email del denunciante.
-   Evento.
-   Email del organizador.
-   Tipo de denuncia.
-   Descripción.
-   Estado.
-   Botón para marcar como inactiva.

## Create.cshtml

Vista pública para iniciar la denuncia.

Incluye:

-   Evento denunciado.
-   Motivo.
-   Email.
-   Descripción.
-   Validaciones.
-   Cancelación.

## ConfirmarCodigo.cshtml

Vista pública para verificar el email.

Incluye:

-   Email.
-   Código de seis dígitos.
-   Confirmación.
-   Cancelación.
-   Reenvío del código.

------------------------------------------------------------------------

# 47. Consideraciones sobre la Session

La clave utilizada para el proceso es:

``` text
DenunciaPendiente
```

Debe utilizarse únicamente durante el proceso de verificación.

Una vez creada la denuncia:

``` csharp
HttpContext.Session.Remove("DenunciaPendiente");
```

La eliminación evita conservar información innecesaria.

Si la Session expira antes de completar la verificación, el sistema no
puede recuperar la denuncia pendiente y redirige al usuario al inicio
mostrando:

``` text
Sesión expirada
```

------------------------------------------------------------------------

# 48. Decisiones de diseño

## ViewModel separado de la entidad

La creación utiliza `CrearDenunciaVM` en lugar de recibir directamente
`Denuncia`.

Esto evita que el usuario controle directamente campos internos como:

``` text
fecha
activa
idDenuncia
```

El Service completa esos valores.

## Verificación antes de persistir

La denuncia no se guarda hasta que el email haya sido verificado.

Esto evita aceptar denuncias asociadas a emails no comprobados.

## Baja lógica

Las denuncias no se eliminan físicamente.

Se utiliza:

``` text
activa = false
```

Esto conserva el historial administrativo.

## Relaciones cargadas en Repository

El Repository carga:

``` text
TipoDenuncia
Evento
Usuario del Evento
```

porque las vistas administrativas necesitan esos datos.

------------------------------------------------------------------------

# 49. Responsabilidades por capa

  Capa                       Responsabilidad
  -------------------------- ------------------------------------------------------------
  View                       Mostrar información y recibir datos
  ViewModel                  Definir los datos que maneja cada formulario
  Controller                 Coordinar el flujo HTTP
  Service                    Aplicar lógica de negocio
  Repository                 Persistir y consultar datos
  Entity                     Representar la información almacenada
  EmailVerificationService   Generar y validar códigos de email
  Session                    Mantener temporalmente la denuncia durante la verificación
  TempData                   Transportar mensajes durante redirecciones

------------------------------------------------------------------------

# 50. Resumen

El módulo de denuncias está diseñado alrededor de dos flujos
independientes:

### Flujo público

``` text
Evento
 ↓
Crear denuncia
 ↓
Verificar email
 ↓
Crear denuncia
 ↓
Confirmar éxito
```

### Flujo administrativo

``` text
Listado
 ↓
Detalle
 ↓
Revisión
 ↓
Desactivación
```

La creación pública utiliza `CrearDenunciaVM`, Session y el sistema
existente de verificación por email.

La administración está protegida mediante la política `Administrador`.

Las denuncias se conservan en la base de datos y se gestionan mediante
un estado lógico (`activa`), evitando eliminaciones físicas y
manteniendo el historial.
