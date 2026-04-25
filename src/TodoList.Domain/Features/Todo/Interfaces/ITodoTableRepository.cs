using TodoList.Domain.Features.Todo.Entities;

namespace TodoList.Domain.Features.Todo.Interfaces;

public interface ITodoTableRepository
{
    Task<TodoTable?> GetByIdAsync(Guid id);
    Task<IEnumerable<TodoTable>> GetPaginatedAsync(int pageIndex, int pageSize);
    Task AddAsync(TodoTable table);
    Task UpdateAsync(TodoTable table);
    Task DeleteAsync(Guid id);
}