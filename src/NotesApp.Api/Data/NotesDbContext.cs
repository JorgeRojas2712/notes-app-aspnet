using Microsoft.EntityFrameworkCore;
using NotesApp.Api.Models;

namespace NotesApp.Api.Data;

// DbContext: la puerta de entrada a la base de datos con Entity Framework Core.
// - DbSet<Note> Notes representa la tabla "Notes" (EF Core la crea a partir
//   de la clase Note: cada propiedad es una columna).
// - El DbContext se registra en Program.cs con AddDbContext y llega al
//   controlador por inyección de dependencias (constructor).
//
// PARA CAMBIAR DE SQLITE A SQL SERVER:
//   1. Instala el paquete: dotnet add package Microsoft.EntityFrameworkCore.SqlServer
//   2. En Program.cs cambia options.UseSqlite(...) por options.UseSqlServer(...)
//   3. Cambia la cadena de conexión en appsettings.json, por ejemplo:
//      "Server=localhost;Database=NotesDb;Trusted_Connection=True;TrustServerCertificate=True"
// SQLite se eligió para este proyecto de estudio porque no requiere instalar
// ningún servidor: la base de datos es un archivo local (notes.db).
public class NotesDbContext : DbContext
{
    public NotesDbContext(DbContextOptions<NotesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Note> Notes => Set<Note>();
}
