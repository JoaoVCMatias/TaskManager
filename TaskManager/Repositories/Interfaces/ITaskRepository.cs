using TaskManager.Models;
using TaskManager.Models.Enums;

namespace TaskManager.Repositories.Interfaces;

public interface ITaskRepository
{
    Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetPagedAsync(
        TaskItemStatus? status, TaskPriority? priority, int page, int pageSize);
    Task<TaskItem?> GetByIdAsync(Guid id);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
}
