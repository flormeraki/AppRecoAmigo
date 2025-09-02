// ============================================
// Archivo: Program.cs
// Descripción: Configura la API minimal con .NET 6+
//              Conecta SQLite, define endpoints básicos
// ============================================

using Microsoft.EntityFrameworkCore;
using AppRecoAmigo.Data;
using AppRecoAmigo.Models;

var builder = WebApplication.CreateBuilder(args);

// =========================
// Registrar servicios
// =========================

// OpenAPI/Swagger para probar endpoints
builder.Services.AddOpenApi();

// Registrar AppDbContext para inyección en endpoints
builder.Services.AddDbContext<AppDbContext>();

var app = builder.Build();

// =========================
// Configurar Middleware
// =========================
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Swagger en desarrollo
}

app.UseHttpsRedirection();

// =========================
// Endpoints de prueba
// =========================

// Endpoint para registrar un usuario
// POST /usuarios
app.MapPost("/usuarios", async (Usuario usuario, AppDbContext db) =>
{
    db.Usuarios.Add(usuario);        // Agrega el usuario a la tabla
    await db.SaveChangesAsync();      // Guarda los cambios en la base
    return Results.Created($"/usuarios/{usuario.Id}", usuario); // Retorna 201 Created
});

// Endpoint para listar preferencias de un usuario
// GET /preferencias/{usuarioId}
app.MapGet("/preferencias/{usuarioId}", async (int usuarioId, AppDbContext db) =>
{
    var prefs = await db.Preferencias
                        .Where(p => p.UsuarioId == usuarioId)
                        .ToListAsync();
    return Results.Ok(prefs); // Retorna 200 OK con la lista de preferencias
});

// Endpoint para agregar una preferencia
// POST /preferencias
app.MapPost("/preferencias", async (Preferencia pref, AppDbContext db) =>
{
    db.Preferencias.Add(pref);       // Agrega la preferencia
    await db.SaveChangesAsync();     // Guarda los cambios
    return Results.Created($"/preferencias/{pref.Id}", pref);
});

// =========================
// Endpoint de ejemplo (opcional)
// =========================
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// =========================
// Ejecutar la aplicación
// =========================
app.Run();

// ============================================
// Registro de tipo de datos para endpoint de ejemplo
// ============================================
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
