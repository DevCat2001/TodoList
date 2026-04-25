using Microsoft.EntityFrameworkCore;
using TodoList.Domain.Features.Todo.Entities;
using TodoList.Domain.Features.Todo.Interfaces;

namespace TodoList.Infrastructure.Persistence.Features.Todo;

public class TodoTableRepository : ITodoTableRepository
{
    private readonly TodoDbContext _context;

    public TodoTableRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<TodoTable?> GetByIdAsync(Guid id)
    {
        return await _context.TodoTables
            .Include(t => t.Items) // Carica anche i TodoItem associati
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<TodoTable>> GetPaginatedAsync(int pageIndex, int pageSize)
    {
        return await _context.TodoTables
            .AsNoTracking()
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task AddAsync(TodoTable table)
    {
        await _context.TodoTables.AddAsync(table);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TodoTable table)
    {
        _context.TodoTables.Update(table);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var table = await _context.TodoTables.FindAsync(id);
        if (table != null)
        {
            _context.TodoTables.Remove(table);
            await _context.SaveChangesAsync();
        }
    }
}