using Microsoft.EntityFrameworkCore;
using TodoList.Domain.Features.Todo.Entities;
using TodoList.Domain.Features.Todo.Interfaces;

namespace TodoList.Infrastructure.Persistence.Features.Todo;

public class TodoTableRepository(TodoDbContext context) : ITodoTableRepository
{
    public async Task<TodoTable?> GetByIdAsync(Guid id)
    {
        return await context.TodoTables
            .Include(t => t.Items) // Carica anche i TodoItem associati
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<TodoTable>> GetPaginatedAsync(int pageIndex, int pageSize)
    {
        return await context.TodoTables
            .AsNoTracking()
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task AddAsync(TodoTable table)
    {
        await context.TodoTables.AddAsync(table);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TodoTable table)
    {
        context.TodoTables.Update(table);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var table = await context.TodoTables.FindAsync(id);
        if (table != null)
        {
            context.TodoTables.Remove(table);
            await context.SaveChangesAsync();
        }
    }
}