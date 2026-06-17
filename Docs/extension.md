# Refactorización de Configuración mediante Métodos de Extensión

## Descripción

Se reorganizó la configuración de la aplicación ASP.NET Core mediante la creación de métodos de extensión para encapsular el registro de dependencias y configuraciones de infraestructura.

El objetivo principal fue reducir la complejidad del archivo `Program.cs`, mejorar la mantenibilidad del proyecto y facilitar la incorporación de nuevas funcionalidades.

## Objetivos

* Simplificar la configuración inicial de la aplicación.
* Centralizar responsabilidades relacionadas con la inyección de dependencias.
* Mejorar la legibilidad de `Program.cs`.
* Facilitar el mantenimiento y la escalabilidad del proyecto.
* Aplicar una mejor separación de responsabilidades.

## Archivos Incorporados

### Configuración de Base de Datos

```text
Extensions/DatabaseExtensions.cs
```

Contiene la configuración del contexto de Entity Framework Core y la conexión a la base de datos MySQL.

### Configuración de Autenticación

```text
Extensions/AuthenticationExtensions.cs
```

Centraliza la configuración de autenticación basada en cookies, incluyendo rutas de acceso, restricciones y configuración de seguridad.

### Configuración de Autorización

```text
Extensions/AuthorizationExtensions.cs
```

Contiene la definición de políticas de autorización utilizadas por la aplicación:

* Administrador
* Organizador
* OrganizadorOAdministrador

### Configuración de Sesión

```text
Extensions/SessionConfigurationExtensions.cs
```

Centraliza la configuración de sesión y caché distribuida en memoria.

### Registro de Repositorios

```text
Extensions/RepositoryExtensions.cs
```

Agrupa el registro de todos los repositorios utilizados por la aplicación mediante inyección de dependencias.

### Registro de Servicios

```text
Extensions/ServiceExtensions.cs
```

Agrupa el registro de los servicios de negocio, servicios auxiliares y clientes HTTP utilizados por la aplicación.

## Archivos Modificados

### Program.cs

```text
Program.cs
```

Se simplificó el archivo principal de arranque de la aplicación reemplazando configuraciones detalladas por llamadas a métodos de extensión especializados.

### Antes

La configuración de:

* Base de datos
* Sesión
* Autenticación
* Autorización
* Servicios
* Repositorios

se encontraba centralizada en `Program.cs`.

### Después

La configuración se delega a métodos de extensión específicos, permitiendo un archivo de inicio más limpio y fácil de mantener.

## Beneficios Obtenidos

* Reducción significativa del tamaño de `Program.cs`.
* Mejor organización del código de infraestructura.
* Menor acoplamiento entre configuraciones.
* Mayor facilidad para localizar y modificar configuraciones específicas.
* Escalabilidad para futuras incorporaciones de servicios y módulos.

## Impacto Funcional

No se realizaron cambios en el comportamiento funcional de la aplicación.

La refactorización corresponde exclusivamente a una mejora estructural orientada a la mantenibilidad, organización y escalabilidad del proyecto.
