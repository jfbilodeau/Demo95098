using Microsoft.EntityFrameworkCore;
using Ordo.Core.Models;

namespace Ordo.Core.Data;

public sealed class OrdoDbContext : DbContext
{
    public OrdoDbContext(DbContextOptions<OrdoDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoItem> Todos => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.HasKey(todo => todo.Id);
            entity.Property(todo => todo.Title).HasMaxLength(200).IsRequired();
            entity.Property(todo => todo.CreatedAtUtc).IsRequired();
            entity.Property(todo => todo.DueDate).IsRequired();
        });
    }
}
