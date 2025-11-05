namespace TaskManagement.Model.Dto;

public record CreateTaskDto(Guid ColumnId, string Name, string? Description, DateTime? DueDate);