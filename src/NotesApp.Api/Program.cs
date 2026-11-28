using Microsoft.EntityFrameworkCore;
using NotesApp.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// 1) Controladores: la API REST vive en Controllers/NotesController.cs
//    (con [ApiController] y rutas /api/notes).
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2) Entity Framework Core con SQLite.
//    La cadena de conexión está en appsettings.json ("DefaultConnection").
//    PARA CAMBIAR A SQL SERVER:
//      - Instala el paquete: dotnet add package Microsoft.EntityFrameworkCore.SqlServer
//      - Cambia esta línea por: options.UseSqlServer(connectionString)
//      - Cambia la cadena en appsettings.json, por ejemplo:
//        "Server=localhost;Database=NotesDb;Trusted_Connection=True;TrustServerCertificate=True"
//    SQLite se eligió para este proyecto de estudio porque no requiere
//    instalar ningún servidor: la base es un archivo local (notes.db).
builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Crea la base de datos y la tabla Notes si no existen.
// Solo para estudio; en producción se usan migraciones:
//   dotnet ef migrations add Inicial
//   dotnet ef database update
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Sirve el frontend mínimo de wwwroot/ (index.html).
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
