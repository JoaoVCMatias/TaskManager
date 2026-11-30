using TaskManager.DTOs;
using TaskManager.Models.Enums;
using TestTaskManager.Fakes;
using TaskManager.Services;

namespace TestTaskManager.Unit;

// Testes das regras de negócio usando o repositório em memória (sem banco).
public class TaskServiceTests
{
    private readonly TaskService _service = new(new FakeTaskRepository());

    [Fact]
    public async Task CreateAsync_ComDadosValidos_CriaTarefaPendente()
    {
        var result = await _service.CreateAsync(new CreateTaskRequest { Title = "  Estudar xUnit  " });

        Assert.Equal("Estudar xUnit", result.Title);
        Assert.Equal(TaskItemStatus.Pending, result.Status);
    }

    [Fact]
    public async Task CreateAsync_ComVencimentoNoPassado_LancaBusinessRuleException()
    {
        var request = new CreateTaskRequest { Title = "Tarefa", DueDate = DateTime.UtcNow.AddDays(-1) };

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task GetAllAsync_FiltraPorPrioridadeEPagina()
    {
        for (var i = 0; i < 3; i++)
            await _service.CreateAsync(new CreateTaskRequest { Title = $"Alta {i}", Priority = TaskPriority.High });
        await _service.CreateAsync(new CreateTaskRequest { Title = "Baixa", Priority = TaskPriority.Low });

        var result = await _service.GetAllAsync(new TaskQueryParameters
        {
            Priority = TaskPriority.High, Page = 1, PageSize = 2
        });

        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public async Task DeleteAsync_IdInexistente_RetornaFalse()
    {
        Assert.False(await _service.DeleteAsync(Guid.NewGuid()));
    }
}
