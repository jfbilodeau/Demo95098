using Microsoft.EntityFrameworkCore;
using Ordo.Core.Data;
using Ordo.Core.Models;

namespace Ordo.Core.Services;

public sealed class TodoService : ITodoService
{
    private readonly OrdoDbContext _dbContext;

    public TodoService(OrdoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Todos
            .OrderByDescending(todo => todo.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<TodoItem> AddAsync(string title, DateOnly dueDate, CancellationToken cancellationToken)
    {
        var normalizedTitle = title?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalizedTitle))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = normalizedTitle,
            IsCompleted = false,
            CreatedAtUtc = DateTime.UtcNow,
            DueDate = dueDate
        };

        _dbContext.Todos.Add(todo);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return todo;
    }

    public async Task<bool> ToggleCompletedAsync(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _dbContext.Todos
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (todo is null)
        {
            return false;
        }

        todo.IsCompleted = !todo.IsCompleted;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _dbContext.Todos
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (todo is null)
        {
            return false;
        }

        _dbContext.Todos.Remove(todo);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
