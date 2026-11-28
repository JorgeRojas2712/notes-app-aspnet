namespace NotesApp.Api.Models;

// Modelo de dominio: una nota.
// - Id es la clave primaria (entero autoincremental, lo genera la base de datos).
// - Title y Content son el contenido de la nota.
// - CreatedAt / UpdatedAt se asignan en el controlador al crear y al actualizar.
public class Note
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
