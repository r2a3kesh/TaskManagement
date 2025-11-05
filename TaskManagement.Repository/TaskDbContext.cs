using Microsoft.EntityFrameworkCore;
using TaskManagement.Model;
using Model = TaskManagement.Model;
namespace TaskManagement.Repository;

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
    {
    }
    
    public DbSet<Model.Task> Tasks  => Set<Model.Task>();
    public DbSet<Model.BoardColumn> BoardColumn   => Set<Model.BoardColumn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BoardColumn>().HasMany(c => c.Tasks).WithOne(t => t.BoardColumn).HasForeignKey(t => t.ColumnId);
    }
}