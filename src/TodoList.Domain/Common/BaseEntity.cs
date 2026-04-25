namespace TodoList.Domain.Common;

public class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
