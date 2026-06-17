# Refactorización de NavBar mediante Vistas Parciales por Rol

## Descripción

Se refactorizó la barra de navegación principal de la aplicación para separar la lógica de visualización de opciones según el tipo de usuario.

Anteriormente, todas las opciones del menú se encontraban centralizadas en una única vista, lo que dificultaba su mantenimiento y escalabilidad. Con esta mejora, cada conjunto de opciones se administra mediante vistas parciales independientes.

## Objetivos

* Mejorar la organización del código de la interfaz.
* Facilitar el mantenimiento de los menús.
* Simplificar futuras modificaciones o ampliaciones de permisos.
* Reducir la complejidad de la vista principal de navegación.
* Favorecer la reutilización de componentes.

## Archivos Incorporados

### Menú General

```text
Views/Shared/_ItemNavBarGeneral.cshtml
```

Contiene los elementos de navegación visibles para todos los usuarios.

### Menú para Usuarios No Autenticados

```text
Views/Shared/_ItemNavBarNoAutenticado.cshtml
```

Contiene las opciones disponibles para visitantes que aún no han iniciado sesión.

### Menú para Usuarios Autenticados

```text
Views/Shared/_ItemNavBarAutenticado.cshtml
```

Contiene las opciones comunes para usuarios con sesión iniciada.

### Menú para Organizadores

```text
Views/Shared/_ItemNavBarOrganizador.cshtml
```

Contiene accesos específicos para usuarios con rol de organizador.

### Menú para Administradores

```text
Views/Shared/_ItemNavBarAdmin.cshtml
```

Contiene las opciones exclusivas para usuarios con privilegios administrativos.

## Archivos Modificados

### NavBar Principal

```text
Views/Shared/_NavBar.cshtml
```

Se modificó para delegar la renderización de los distintos bloques de navegación a las vistas parciales correspondientes según el estado de autenticación y el rol del usuario.

## Beneficios Obtenidos

* Menor acoplamiento entre opciones de navegación.
* Código más limpio y legible.
* Mayor facilidad para incorporar nuevos roles.
* Reducción del riesgo de errores al modificar menús.
* Mejor separación de responsabilidades dentro de la capa de presentación.

## Impacto Funcional

No se modificó el comportamiento funcional de la navegación. El cambio corresponde exclusivamente a una reorganización estructural de las vistas para mejorar la mantenibilidad del proyecto.
