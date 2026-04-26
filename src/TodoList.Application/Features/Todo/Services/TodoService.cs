using TodoList.Application.Features.Todo.Dtos;
using TodoList.Application.Features.Todo.Interfaces;
using TodoList.Domain.Features.Todo.Entities;
using TodoList.Domain.Features.Todo.Interfaces;

namespace TodoList.Application.Features.Todo.Services;

public sealed class TodoService : ITodoService
{
    private readonly ITodoTableRepository _repository;

    public TodoService(ITodoTableRepository repository)
    {
        _repository = repository;
    }

    public async Task<TodoTableDto?> GetTableByIdAsync(Guid id)
    {
        var table = await _repository.GetByIdAsync(id);
        if (table == null) return null;

        // Mapping manuale
        return new TodoTableDto(
            table.Id,
            table.Title,
            table.Description,
            table.Items.Select(i => new TodoItemDto(i.Id, i.Title, i.Description, i.Status.ToString())).ToList()
        );
    }

    public async Task<Guid> CreateTableAsync(string title, string? description)
    {
        var table = new TodoTable(title, description);
        await _repository.AddAsync(table);
        return table.Id;
    }

    public async Task AddItemToTableAsync(Guid tableId, string title, string? description)
    {
        var table = await _repository.GetByIdAsync(tableId);
        if (table == null) throw new Exception("Table not found");

        table.AddItem(title, description);
        await _repository.UpdateAsync(table);
    }
}