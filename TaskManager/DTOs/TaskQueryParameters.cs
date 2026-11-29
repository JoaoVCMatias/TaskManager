using System.ComponentModel.DataAnnotations;
using TaskManager.Models.Enums;

namespace TaskManager.DTOs;

public class TaskQueryParameters
{
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
