using Microsoft.AspNetCore.Mvc;
using TaskManager.DTOs;
using TaskManager.Services;
using TaskManager.Services.Interfaces;

namespace TaskManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(ITaskService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<TaskResponse>>> GetAll([FromQuery] TaskQueryParameters query) =>
        Ok(await service.GetAllAsync(query));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskResponse>> GetById(Guid id)
    {
        var task = await service.GetByIdAsync(id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponse>> Create(CreateTaskRequest request)
    {
        try
        {
            var task = await service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(new ProblemDetails { Title = ex.Message, Status = 400 });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TaskResponse>> Update(Guid id, UpdateTaskRequest request)
    {
        try
        {
            var task = await service.UpdateAsync(id, request);
            return task is null ? NotFound() : Ok(task);
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(new ProblemDetails { Title = ex.Message, Status = 400 });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound();
}
