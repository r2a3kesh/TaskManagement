using Microsoft.EntityFrameworkCore;
using Model = TaskManagement.Model;

namespace TaskManagement.Repository;

public class TaskRepository(TaskDbContext taskDbContext) : ITaskRepository
{
    private readonly TaskDbContext _taskDbContext = taskDbContext;

    public async Task<Model.Task> CreateTaskAsync(Guid columnId, string name, string? description, DateTime? deadline)
    {
        Model.BoardColumn column = null;
        if (columnId == Guid.Empty)
        {
            column = await taskDbContext.BoardColumn.FirstOrDefaultAsync(c => c.Name == "To Do");
            if (column == null)
            {
                await _taskDbContext.BoardColumn.AddAsync(column); 
                await _taskDbContext.SaveChangesAsync();
            }
        }
        else
        {
            column = await _taskDbContext.BoardColumn.FindAsync(columnId);
            if (column == null)
                throw new ArgumentException("Group Column not found");
        } 
        var task =  new Model.Task { Name = name, Description = description, DueDate = deadline, ColumnId = column.Id };
        _taskDbContext.Tasks.Add(task);
        await _taskDbContext.SaveChangesAsync();
        return task;
    }

    public Task<Model.Task> GetTaskAsync(Guid id)
    {
       return _taskDbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Model.Task> UpdateTaskAsync(Model.Task updatedTask)
    {
        var existingTask = await _taskDbContext.Tasks.FirstOrDefaultAsync(t => t.Id == updatedTask.Id);
        if (existingTask == null)
        {
            throw new ArgumentException("Task not found");
        }
        existingTask.Name = updatedTask.Name;
        existingTask.Description = updatedTask.Description;
        existingTask.DueDate = updatedTask.DueDate;
        existingTask.ColumnId = updatedTask.ColumnId;
        existingTask.BoardColumn = updatedTask.BoardColumn;
        await _taskDbContext.SaveChangesAsync();
        return updatedTask;
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        var existingTask = await _taskDbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        if (existingTask == null)
            return false;
        _taskDbContext.Remove(existingTask);
        await _taskDbContext.SaveChangesAsync();
        return true;
    }

    public async Task UpdateStatusAsync(Guid id, Guid columnId)
    {
        var existingTask = await _taskDbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (existingTask == null)
        {
            throw new ArgumentException("Task not found");
        }
        var column = await _taskDbContext.BoardColumn.FirstOrDefaultAsync(c => c.Id == columnId);
        if (column == null)
        {
            throw new ArgumentException("Task not found");
        }
        existingTask.ColumnId = column.Id;
        await _taskDbContext.SaveChangesAsync();
        
    }
}