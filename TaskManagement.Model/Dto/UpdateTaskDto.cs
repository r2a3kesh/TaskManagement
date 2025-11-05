namespace TaskManagement.Model.Dto;

public record UpdateTaskDto(string Name, string? Description, DateTime? DueDate, bool IsFavourite);