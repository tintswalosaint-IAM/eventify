using System.Text;
using EventifyApi.Data;
using EventifyApi.Endpoints;
using EventifyApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ── Database ──────────────────────────────────────────────────────────────────
// SQLite via Entity Framework Core — database file is eventify.db in the project root
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=eventify.db"));

// ── Authentication — JWT Bearer ───────────────────────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Jwt:Secret must be set in appsettings.json");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "eventify",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "eventify",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        };
    });

builder.Services.AddAuthorization();

// ── Application Services ──────────────────────────────────────────────────────
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SlugService>();

// ── CORS — allow all origins in development ───────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ── Swagger / OpenAPI ─────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Eventify API",
        Version = "v1",
        Description = "API for creating and sharing digital event programs"
    });

    // Add JWT auth to Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Enter: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────────────────────────────────────
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Eventify API v1");
        c.RoutePrefix = "swagger";
    });
}

// Serve static files from wwwroot (HTML, CSS, JS, uploads)
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// ── API Endpoints ─────────────────────────────────────────────────────────────
app.MapAuthEndpoints();
app.MapTemplateEndpoints();
app.MapProgramEndpoints();
app.MapSectionEndpoints();
app.MapMediaEndpoints();

// ── SPA-like routing: /p/{slug} serves program.html ──────────────────────────
// This allows the frontend to read the slug from the URL and call the API
app.MapGet("/p/{slug}", async (string slug, HttpContext ctx) =>
{
    var htmlPath = Path.Combine(app.Environment.WebRootPath, "program.html");
    if (!File.Exists(htmlPath))
    {
        ctx.Response.StatusCode = 404;
        return;
    }
    ctx.Response.ContentType = "text/html";
    await ctx.Response.SendFileAsync(htmlPath);
});

// ── Seed Data ─────────────────────────────────────────────────────────────────
// Seeds default templates if the database is empty
SeedData.Initialize(app);

app.Run();
