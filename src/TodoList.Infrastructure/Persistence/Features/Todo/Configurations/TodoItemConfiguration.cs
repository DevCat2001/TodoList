using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoList.Domain.Features.Todo.Entities;

namespace TodoList.Infrastructure.Persistence.Features.Todo.Configurations;

public class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Title)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(i => i.Status)
            .HasConversion<string>() // Salva l'enum come stringa nel DB
            .IsRequired();
    }
}