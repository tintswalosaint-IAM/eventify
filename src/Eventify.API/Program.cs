// Eventify API — entry point
// Sets up the .NET web application with EF Core (SQLite), CORS for the frontend,
// and auto-creates the database on first run.
using Eventify.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---

// EF Core with SQLite — database file stored in the project root
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=eventify.db"));

builder.Services.AddControllers();

// Allow the frontend (served on a different port during dev) to call the API
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5500",   // VS Code Live Server
                "http://127.0.0.1:5500",
                "http://localhost:3000",   // any local dev server
                "http://localhost:8080",
                "null"                     // file:// origin for opening HTML directly
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// --- Auto-migrate: create the SQLite database and tables on first run ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // creates tables from model if DB doesn't exist
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();

// Serve the frontend static files from the wwwroot folder
app.UseDefaultFiles();
app.UseStaticFiles();

// Route /program/{slug} to program.html (the public viewer page)
app.MapFallback("/program/{slug}", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.SendFileAsync(
        System.IO.Path.Combine(app.Environment.WebRootPath, "program.html"));
});

app.Run();
