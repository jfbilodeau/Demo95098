using Ordo.Core.Models;

namespace Ordo.Core.Services;

public interface ITodoService
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken);

    Task<TodoItem> AddAsync(string title, DateOnly dueDate, CancellationToken cancellationToken);

    Task<bool> ToggleCompletedAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
