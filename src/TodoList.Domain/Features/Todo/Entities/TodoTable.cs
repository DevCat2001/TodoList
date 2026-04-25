using TodoList.Domain.Common;
using TodoList.Domain.Features.Todo.Enums;

namespace TodoList.Domain.Features.Todo.Entities;

public class TodoTable : BaseEntity
{
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }

    private readonly List<TodoItem> _item = new();
    public virtual IReadOnlyCollection<TodoItem> Items => _item.AsReadOnly();

    private TodoTable() { }
    public TodoTable(string title, string? description = null)
    {
        Id = Guid.NewGuid();
        // il titolo è obbligatorio, mentre la descrizione è opzionale
        this.UpdateTitle(title);
        Description = description;
    }

    public void UpdateTitle(string newTitle)
    {
        // il titolo è obbligatorio, non può essere null o vuoto
        if (string.IsNullOrWhiteSpace(newTitle))
            throw new ArgumentException("Title is required");
        Title = newTitle;
    }

    public void UpdateDescription(string? newDescription)
    {
        Description = newDescription; // La descrizione può essere null o vuota
    }

    public void AddItem(string title, string? description = null)
    {
        _item.Add(new TodoItem(this.Id, title, description));
    }

    public void UpdateItem(Guid itemId, string newTitle, string? newDescription = null, TodoStatus? newStatus = TodoStatus.Pending)
    {
        var item = _item.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            if (item.Title != newTitle)
                item.UpdateTitle(newTitle);
            //se il nuovo status è diverso dallo status attuale, allora aggiorno lo status
            if (newStatus.HasValue && item.Status != newStatus.Value)
                item.UpdateStatus(newStatus.Value);
            item.UpdateDescription(newDescription); // la descrizione è libera
        }
        else throw new InvalidOperationException("Item not found");
    }

    public void RemoveItem(Guid itemId)
    {
        var item = _item.FirstOrDefault(i => i.Id == itemId);
        if (item != null) _item.Remove(item);
        else throw new InvalidOperationException("Item not found");
    }
}