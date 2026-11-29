using System.ComponentModel.DataAnnotations;
using TaskManager.Models.Enums;

namespace TaskManager.DTOs;

public class UpdateTaskRequest
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [EnumDataType(typeof(TaskItemStatus))]
    public TaskItemStatus Status { get; set; }

    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority Priority { get; set; }

    public DateTime? DueDate { get; set; }
}
