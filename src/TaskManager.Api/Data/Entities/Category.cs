namespace TaskManager.Api.Data.Entities;

public sealed class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#000000";
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = [];
}
