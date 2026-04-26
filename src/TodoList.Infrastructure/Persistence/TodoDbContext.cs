using Microsoft.EntityFrameworkCore;
using TodoList.Domain.Features.Todo.Entities;

namespace TodoList.Infrastructure.Persistence;

public sealed class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

    public DbSet<TodoTable> TodoTables => Set<TodoTable>();
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Applica automaticamente tutte le configurazioni Fluent API 
        // trovate in questo assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TodoDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}