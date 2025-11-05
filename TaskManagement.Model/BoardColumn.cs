namespace TaskManagement.Model;

public class BoardColumn
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public IList<Task> Tasks { get; set; }
}