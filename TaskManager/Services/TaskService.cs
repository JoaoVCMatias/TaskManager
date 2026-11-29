using TaskManager.DTOs;
using TaskManager.Models;
using TaskManager.Repositories.Interfaces;
using TaskManager.Services.Interfaces;

namespace TaskManager.Services;

public class TaskService(ITaskRepository repository) : ITaskService
{
    public async Task<PagedResult<TaskResponse>> GetAllAsync(TaskQueryParameters query)
    {
        var (items, total) = await repository.GetPagedAsync(
            query.Status, query.Priority, query.Page, query.PageSize);

        return new PagedResult<TaskResponse>
        {
            Items = items.Select(TaskResponse.FromEntity).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total
        };
    }

    public async Task<TaskResponse?> GetByIdAsync(Guid id)
    {
        var task = await repository.GetByIdAsync(id);
        return task is null ? null : TaskResponse.FromEntity(task);
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request)
    {
        ValidateDueDate(request.DueDate);

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Priority = request.Priority,
            DueDate = request.DueDate
        };

        await repository.AddAsync(task);
        return TaskResponse.FromEntity(task);
    }

    public async Task<TaskResponse?> UpdateAsync(Guid id, UpdateTaskRequest request)
    {
        var task = await repository.GetByIdAsync(id);
        if (task is null) return null;

        if (request.DueDate != task.DueDate) ValidateDueDate(request.DueDate);

        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await repository.UpdateAsync(task);
        return TaskResponse.FromEntity(task);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var task = await repository.GetByIdAsync(id);
        if (task is null) return false;

        await repository.DeleteAsync(task);
        return true;
    }

    // Regra de negócio: vencimento não pode estar no passado.
    private static void ValidateDueDate(DateTime? dueDate)
    {
        if (dueDate.HasValue && dueDate.Value.Date < DateTime.UtcNow.Date)
            throw new BusinessRuleException("A data de vencimento não pode estar no passado.");
    }
}
