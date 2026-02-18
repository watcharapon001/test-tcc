using Domain.Common;

namespace Domain.Entities;

public class TodoItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Note { get; set; }
    public bool Done { get; set; }
}
