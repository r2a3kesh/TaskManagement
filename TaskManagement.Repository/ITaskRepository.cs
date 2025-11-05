using Model = TaskManagement.Model;
namespace TaskManagement.Repository;

public interface ITaskRepository
{
    Task<Model.Task> CreateTaskAsync(Guid columnId, string name, string? description, DateTime? deadline);
    Task<Model.Task> GetTaskAsync(Guid id);
    Task<Model.Task> UpdateTaskAsync(Model.Task updatedTask);
    Task<bool> DeleteTaskAsync(Guid id);
    
    Task UpdateStatusAsync(Guid id, Guid columnId);
}