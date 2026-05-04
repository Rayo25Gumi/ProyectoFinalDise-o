# Proyecto MP09 - Gestión de Películas

## Justificación y motivación

Aplicación web para gestionar una lista de películas, consumiendo una API externa
de chistes como demostración de integración de servicios web. El objetivo es
practicar la arquitectura MVC con .NET Core y el acceso a base de datos MySQL.

## Esquema de arquitectura

[Usuario] → [Vista Razor] → [Controlador] → [Modelo] → [Base de datos MySQL]
↘ [API externa (Jokes API)]

## Explicación del código MVC

- **Modelo**: `Pelicula.cs` define la entidad con sus propiedades (Id, Titulo, Director, Anyo).
  `AppDbContext.cs` gestiona la conexión con MySQL mediante Entity Framework.
  `JokeModel.cs` mapea la respuesta JSON de la API externa.

- **Vista**: Las vistas Razor en `Views/Home` y `Views/Peliculas` muestran
  los datos con HTML semántico y Bootstrap para el diseño responsive.

- **Controlador**: `HomeController` consume la API externa con HttpClient
  y deserializa el JSON con Newtonsoft.Json. `PeliculasController` realiza
  las operaciones CRUD completas en la base de datos.

## Rutas implementadas

| Ruta                | Método | Descripción                           |
| ------------------- | ------ | ------------------------------------- |
| `/`                 | GET    | Página principal con chiste de la API |
| `/Peliculas`        | GET    | Lista todas las películas de la BD    |
| `/Peliculas/Create` | GET    | Formulario para crear película        |
| `/Peliculas/Create` | POST   | Guarda la nueva película en la BD     |
| `/Peliculas/Edit`   | GET    | Formulario para editar película       |
| `/Peliculas/Edit`   | POST   | Guarda los cambios en la BD           |
| `/Peliculas/Delete` | GET    | Elimina una película de la BD         |

## Propuestas de mejora y nuevas funcionalidades

- Implementar autenticación de usuarios con ASP.NET Identity
- Añadir paginación a la lista de películas
- Consumir una API de películas real como TMDB
- Añadir búsqueda y filtrado por director o año
- Añadir validación de formularios en el lado del cliente

## Enlace a la web publica

http://marcgumi-001-site1.jtempurl.com
