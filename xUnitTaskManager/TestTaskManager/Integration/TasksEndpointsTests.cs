using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TaskManager.DTOs;

namespace TestTaskManager.Integration;

public class TasksEndpointsTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_ComDadosValidos_Retorna201EPodeSerConsultada()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks",
            new { title = "Escrever README", priority = "High" }, Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<TaskResponse>(Json);

        var get = await _client.GetAsync($"/api/tasks/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
    }

    [Fact]
    public async Task Post_SemTitulo_Retorna400()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new { title = "" }, Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_IdInexistente_Retorna404()
    {
        var response = await _client.GetAsync($"/api/tasks/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_ComDadosValidos_AtualizaTarefa()
    {
        var created = await _client.PostAsJsonAsync("/api/tasks",
            new { title = "Escrever README", priority = "High" }, Json);
        var task = await created.Content.ReadFromJsonAsync<TaskResponse>(Json);

        var updated = await _client.PutAsJsonAsync($"/api/tasks/{task!.Id}",
            new { title = "Escrever README atualizado", priority = "Medium" }, Json);

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var updatedTask = await updated.Content.ReadFromJsonAsync<TaskResponse>(Json);
        Assert.Equal("Escrever README atualizado", updatedTask!.Title);
        Assert.Equal("Medium", updatedTask.Priority.ToString());
    }

    [Fact]
    public async Task Delete_IdInexistente_Retorna404()
    {
        var response = await _client.DeleteAsync($"/api/tasks/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_IdExistente_Retorna204(){
        var created = await _client.PostAsJsonAsync("/api/tasks",
            new { title = "Escrever README", priority = "High" }, Json);
        var task = await created.Content.ReadFromJsonAsync<TaskResponse>(Json);

        var deleted = await _client.DeleteAsync($"/api/tasks/{task!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }
}
