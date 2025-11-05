namespace TaskManagement.Model.Dto;

public class TaskResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public Guid ColumnId { get; set; }
}
