using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApp.Api.Data;
using NotesApp.Api.Models;

namespace NotesApp.Api.Controllers;

// Controlador de la API REST de notas.
// Ruta base: /api/notes
// El DbContext llega por inyección de dependencias (constructor).
// [ApiController] activa validación automática y respuestas 400 si el
// cuerpo de la petición no es válido.
[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly NotesDbContext _context;

    public NotesController(NotesDbContext context)
    {
        _context = context;
    }

    // GET /api/notes?search=texto
    // LINQ en acción:
    //   - Where(...) filtra las notas cuyo título o contenido contiene el texto.
    //   - OrderByDescending(...) ordena de la más reciente a la más antigua.
    //   - ToListAsync() ejecuta la consulta SQL generada por EF Core.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetAll([FromQuery] string? search = null)
    {
        var query = _context.Notes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(n => n.Title.Contains(search) || n.Content.Contains(search));
        }

        var notes = await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return Ok(notes);
    }

    // GET /api/notes/5
    // LINQ: FirstOrDefaultAsync devuelve la primera coincidencia o null.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Note>> GetById(int id)
    {
        var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id);

        if (note is null)
        {
            return NotFound();
        }

        return Ok(note);
    }

    // POST /api/notes
    // Crea una nota. El cliente manda Title y Content; el servidor pone
    // las fechas y la base de datos genera el Id.
    [HttpPost]
    public async Task<ActionResult<Note>> Create(Note note)
    {
        note.CreatedAt = DateTime.UtcNow;
        note.UpdatedAt = DateTime.UtcNow;

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        // 201 Created + encabezado Location: /api/notes/{id}
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    // PUT /api/notes/5
    // Actualiza título y contenido de una nota existente.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Note updated)
    {
        var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id);

        if (note is null)
        {
            return NotFound();
        }

        note.Title = updated.Title;
        note.Content = updated.Content;
        note.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/notes/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id);

        if (note is null)
        {
            return NotFound();
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
