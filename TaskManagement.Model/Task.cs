namespace TaskManagement.Model;

public class Task
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsFavourite { get; set; }
    public Guid ColumnId { get; set; }
    public BoardColumn BoardColumn { get; set; }
}