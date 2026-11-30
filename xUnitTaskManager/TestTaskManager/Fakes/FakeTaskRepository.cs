using System.Collections.Concurrent;
using TaskManager.Models;
using TaskManager.Models.Enums;
using TaskManager.Repositories.Interfaces;

namespace TaskManager.Repositories;

// Implementação temporária em memória. Será substituída pela versão com EF Core.
public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();

    public Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetPagedAsync(
        TaskItemStatus? status, TaskPriority? priority, int page, int pageSize)
    {
        var query = _tasks.Values.AsEnumerable();

        if (status.HasValue) query = query.Where(t => t.Status == status);
        if (priority.HasValue) query = query.Where(t => t.Priority == priority);

        var filtered = query.OrderByDescending(t => t.CreatedAt).ToList();
        IReadOnlyList<TaskItem> items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult((items, filtered.Count));
    }

    public Task<TaskItem?> GetByIdAsync(Guid id) =>
        Task.FromResult(_tasks.TryGetValue(id, out var task) ? task : null);

    public Task AddAsync(TaskItem task)
    {
        _tasks[task.Id] = task;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(TaskItem task)
    {
        _tasks[task.Id] = task;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(TaskItem task)
    {
        _tasks.TryRemove(task.Id, out _);
        return Task.CompletedTask;
    }
}
