using TodoList.Domain.Common;
using TodoList.Domain.Features.Todo.Enums;

namespace TodoList.Domain.Features.Todo.Entities;

public class TodoItem : BaseEntity
{
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public TodoStatus Status { get; private set; }
    public Guid TodoTableId { get; private set; }

    private TodoItem() { }
    internal TodoItem(Guid tableId, string title, string? description = null)
    {
        // l'ID della tabella è obbligatorio, così come il titolo dell'item
        if (tableId == Guid.Empty) throw new ArgumentException("Table ID is required");
        TodoTableId = tableId;
        this.UpdateTitle(title);
        Description = description;
        // lo status di default è pending
        Status = TodoStatus.Pending;
    }
    internal void UpdateDescription(string? description) => Description = description;

    public void UpdateTitle(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
            throw new ArgumentException("Title is required");
        Title = newTitle;
    }

    public void UpdateStatus(TodoStatus newStatus)
    {
        Status = newStatus;
    }
}