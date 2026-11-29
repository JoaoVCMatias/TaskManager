using TaskManager.DTOs;

namespace TaskManager.Services.Interfaces;

public interface ITaskService
{
    Task<PagedResult<TaskResponse>> GetAllAsync(TaskQueryParameters query);
    Task<TaskResponse?> GetByIdAsync(Guid id);
    Task<TaskResponse> CreateAsync(CreateTaskRequest request);
    Task<TaskResponse?> UpdateAsync(Guid id, UpdateTaskRequest request);
    Task<bool> DeleteAsync(Guid id);
}
