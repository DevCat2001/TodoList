using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TodoList.Application.Features.Todo.Interfaces;
using TodoList.Application.Features.Todo.Services;
using TodoList.Domain.Features.Todo.Interfaces;
using TodoList.Infrastructure.Persistence;
using TodoList.Infrastructure.Persistence.Features.Todo;

var builder = WebApplication.CreateBuilder(args);

// --- Registrazione Servizi (Dependency Injection) ---

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Infrastructure: Configurazione Database
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrazione Repository e Servizi
builder.Services.AddScoped<ITodoTableRepository, TodoTableRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();

var app = builder.Build();

// --- Pipeline HTTP ---

if (app.Environment.IsDevelopment())
{
    // Abilita l'endpoint OpenAPI (openapi.json)
    app.MapOpenApi();

    // Configura Scalar all'indirizzo /scalar-ui
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Todo List API")
               .WithTheme(ScalarTheme.Moon)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();