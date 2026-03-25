using Microsoft.EntityFrameworkCore;
using Ordo.Core.Data;
using Ordo.Core.Services;

namespace Ordo.Tests;

public class TodoServiceTests
{
    [Fact]
    public async Task AddAsync_AddsTodo()
    {
        using var dbContext = CreateDbContext();
        var service = new TodoService(dbContext);

        var created = await service.AddAsync("Ship first version", CancellationToken.None);
        var todos = await service.GetAllAsync(CancellationToken.None);

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Single(todos);
        Assert.Equal("Ship first version", todos[0].Title);
        Assert.False(todos[0].IsCompleted);
    }

    [Fact]
    public async Task AddAsync_EmptyTitle_ThrowsArgumentException()
    {
        using var dbContext = CreateDbContext();
        var service = new TodoService(dbContext);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync("   ", CancellationToken.None));
    }

    [Fact]
    public async Task ToggleCompletedAsync_WhenTodoExists_TogglesState()
    {
        using var dbContext = CreateDbContext();
        var service = new TodoService(dbContext);
        var todo = await service.AddAsync("Write tests", CancellationToken.None);

        var updated = await service.ToggleCompletedAsync(todo.Id, CancellationToken.None);
        var todos = await service.GetAllAsync(CancellationToken.None);

        Assert.True(updated);
        Assert.True(todos[0].IsCompleted);
    }

    [Fact]
    public async Task DeleteAsync_WhenTodoDoesNotExist_ReturnsFalse()
    {
        using var dbContext = CreateDbContext();
        var service = new TodoService(dbContext);

        var deleted = await service.DeleteAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(deleted);
    }

    private static OrdoDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<OrdoDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new OrdoDbContext(options);
    }
}
