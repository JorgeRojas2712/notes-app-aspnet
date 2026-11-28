# Notes App — ASP.NET Core (C#)

> **Proyecto de estudio / personal.** Es un ejercicio para aprender C# y
> ASP.NET Core. No es trabajo profesional ni código de producción: es una
> app de notas sencilla para practicar Web API, Entity Framework Core y LINQ.

## Qué hace

API REST para gestionar notas, con un frontend mínimo (una página HTML/JS)
que la consume.

- **Crear** una nota: título y contenido.
- **Listar** todas las notas (de la más reciente a la más antigua) y
  **buscar** por texto (`GET /api/notes?search=...`).
- **Leer** una nota por id, **actualizarla** y **eliminarla**.

## Cómo correrlo

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
(`dotnet --version` debe mostrar 8.x).

```bash
cd src/NotesApp.Api
dotnet run
```

- API: <http://localhost:5000/api/notes>
- Frontend: <http://localhost:5000/> (sirve `wwwroot/index.html`)
- Swagger (documentación interactiva): <http://localhost:5000/swagger>

La base de datos es un archivo SQLite (`notes.db`) que se crea solo al
arrancar. No hay que instalar SQL Server.

## Estructura del proyecto

```text
src/NotesApp.Api/
├── Program.cs                  # Arranque: servicios, base de datos, rutas
├── appsettings.json            # Cadena de conexión (SQLite)
├── Models/
│   └── Note.cs                 # Modelo: Id, Title, Content, CreatedAt, UpdatedAt
├── Data/
│   ├── NotesDbContext.cs       # EF Core: la puerta a la base de datos
│   └── AdoNetExample.cs        # Ejemplo aparte de ADO.NET clásico (estudio)
├── Controllers/
│   └── NotesController.cs      # Endpoints REST (CRUD) con LINQ
└── wwwroot/
    └── index.html              # Frontend mínimo (fetch a la API)
```

## Guía de estudio: qué es cada parte

### 1. El modelo — `Models/Note.cs`
Una clase de C# que representa una nota. Cada propiedad es una columna de
la tabla `Notes`. `Id` es la clave primaria (entero autoincremental).

### 2. El DbContext — `Data/NotesDbContext.cs`
Es la clase que conecta con la base de datos usando **Entity Framework
Core**. `DbSet<Note> Notes` representa la tabla. EF Core traduce las
consultas LINQ a SQL por ti.

### 3. El controlador — `Controllers/NotesController.cs`
Cada método es un endpoint HTTP:
- `GET /api/notes` → lista (con búsqueda opcional)
- `GET /api/notes/{id}` → una nota
- `POST /api/notes` → crea (devuelve 201 Created)
- `PUT /api/notes/{id}` → actualiza (devuelve 204 No Content)
- `DELETE /api/notes/{id}` → elimina (devuelve 204 No Content)

El controlador recibe el `NotesDbContext` por **inyección de
dependencias** (constructor): no lo crea él, ASP.NET Core se lo entrega.
Eso se configura en `Program.cs` con `AddDbContext`.

### 4. LINQ — dónde se ve
En `NotesController.cs`:
- `Where(n => n.Title.Contains(search) || ...)` — filtra en la base.
- `OrderByDescending(n => n.CreatedAt)` — ordena.
- `FirstOrDefaultAsync(n => n.Id == id)` — busca una nota o devuelve `null`.
- `ToListAsync()` — ejecuta la consulta y trae los resultados.

LINQ es escribir consultas sobre colecciones (o tablas, vía EF Core) con
sintaxis de C# en lugar de SQL a mano.

### 5. ADO.NET clásico — `Data/AdoNetExample.cs`
Ejemplo aparte que muestra la forma manual de consultar SQL Server:
`SqlConnection` → `SqlCommand` → `SqlDataReader`, con parámetros
(`@desde`) para evitar inyección SQL. **No se usa en la API**; está solo
para estudiar la diferencia con EF Core.

### 6. `Program.cs` — el arranque
- `AddControllers()` registra los controladores.
- `AddDbContext(...)` registra el DbContext con SQLite.
- `EnsureCreated()` crea la base y la tabla si no existen.
- `UseDefaultFiles()` + `UseStaticFiles()` sirven el frontend.
- `MapControllers()` activa las rutas `/api/notes`.

## Endpoints con ejemplos (curl)

```bash
# Listar todas
curl http://localhost:5000/api/notes

# Buscar por texto
curl "http://localhost:5000/api/notes?search=estudio"

# Una nota por id
curl http://localhost:5000/api/notes/1

# Crear
curl -X POST http://localhost:5000/api/notes \
  -H "Content-Type: application/json" \
  -d '{"title":"Estudiar LINQ","content":"Practicar Where, OrderBy y FirstOrDefault"}'

# Actualizar
curl -X PUT http://localhost:5000/api/notes/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Estudiar LINQ (listo)","content":"Ya practiqué las consultas"}'

# Eliminar
curl -X DELETE http://localhost:5000/api/notes/1
```

## Cambiar de SQLite a SQL Server

1. Instala el paquete:
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer
   ```
2. En `Program.cs` cambia `options.UseSqlite(...)` por
   `options.UseSqlServer(connectionString)`.
3. En `appsettings.json` cambia la cadena de conexión, por ejemplo:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=NotesDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

## Ejercicios para seguir estudiando

1. Agrega paginación: `GET /api/notes?page=1&pageSize=10` con
   `Skip()` y `Take()` (LINQ).
2. Agrega validación: que `Title` no pueda estar vacío
   (`[Required]` en el modelo).
3. Agrega un campo `IsPinned` y un endpoint para fijar notas
   (`OrderByDescending(n => n.IsPinned)`).
4. Escribe una prueba con xUnit que cree una nota y la lea de vuelta.
5. Cambia el proyecto a SQL Server siguiendo la sección anterior.

## Tecnologías usadas

- C# / ASP.NET Core 8 (Web API)
- Entity Framework Core 8 + SQLite
- LINQ
- ADO.NET clásico (`Microsoft.Data.SqlClient`, solo ejemplo de estudio)
- HTML + JavaScript (frontend mínimo, `fetch`)
