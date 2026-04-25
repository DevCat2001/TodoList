using TodoList.Application.Features.Todo.Dtos;

namespace TodoList.Application.Features.Todo.Interfaces;

public interface ITodoService
{
    Task<TodoTableDto?> GetTableByIdAsync(Guid id);
    Task<Guid> CreateTableAsync(string title, string? description);
    Task AddItemToTableAsync(Guid tableId, string title, string? description);
}
