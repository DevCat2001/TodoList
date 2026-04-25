using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoList.Domain.Features.Todo.Entities;

namespace TodoList.Infrastructure.Persistence.Features.Todo.Configurations;

public class TodoTableConfiguration : IEntityTypeConfiguration<TodoTable>
{
    public void Configure(EntityTypeBuilder<TodoTable> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        // Relazione 1-N: Una tabella ha molti item
        builder.HasMany(t => t.Items)
            .WithOne()
            .HasForeignKey(i => i.TodoTableId)
            .OnDelete(DeleteBehavior.Cascade);

        // Serve per permettere a EF di accedere al campo privato _item
        builder.Metadata.FindNavigation(nameof(TodoTable.Items))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}