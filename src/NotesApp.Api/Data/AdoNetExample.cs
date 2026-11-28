// ============================================================================
// EJEMPLO DE ESTUDIO — ADO.NET CLÁSICO (no se usa en la API de notas)
// ----------------------------------------------------------------------------
// ADO.NET es la forma "manual" de hablar con SQL Server desde C#:
// abres una SqlConnection, creas un SqlCommand con una consulta SQL escrita
// a mano, y lees las filas con un SqlDataReader.
//
// En proyectos modernos se prefiere Entity Framework Core (ver
// NotesDbContext.cs), porque evita escribir SQL a mano y mapea las tablas
// a clases de C#.
//
// Esta clase existe SOLO para estudiar cómo funciona ADO.NET. La API de
// notas NO la usa. Para probarla necesitarías un SQL Server real y una
// cadena de conexión válida (por eso el método la recibe como parámetro).
// ============================================================================
using Microsoft.Data.SqlClient;

namespace NotesApp.Api.Data;

public static class AdoNetExample
{
    /// <summary>
    /// Devuelve los títulos de las notas guardadas en una tabla "Notes"
    /// de SQL Server, usando ADO.NET clásico.
    /// </summary>
    /// <param name="connectionString">
    /// Cadena de conexión a SQL Server, por ejemplo:
    /// "Server=localhost;Database=NotesDb;Trusted_Connection=True;TrustServerCertificate=True"
    /// </param>
    public static List<string> ObtenerTitulos(string connectionString)
    {
        var titulos = new List<string>();

        // "using" garantiza que la conexión se cierre aunque haya un error.
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        // El parámetro @desde evita inyección SQL:
        // nunca concatenes valores directamente dentro del texto SQL.
        using var command = new SqlCommand(
            "SELECT Title FROM Notes WHERE CreatedAt >= @desde ORDER BY CreatedAt DESC",
            connection);
        command.Parameters.AddWithValue("@desde", DateTime.UtcNow.AddDays(-30));

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            // GetString(0) lee la primera columna (Title) de la fila actual.
            titulos.Add(reader.GetString(0));
        }

        return titulos;
    }
}
