using Reddish.Domain.Enums;

namespace Reddish.Application.DTOs.Tasks;

public class CreateTaskRequest
{
    public Guid? CategoryId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDateUtc { get; set; }

    public int? EstimatedMinutes { get; set; }
}