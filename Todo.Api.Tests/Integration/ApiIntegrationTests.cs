using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Todo.Api.Controllers;
using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Enums;
using Todo.Api.Domain.ValueObjects;
using Todo.Api.Infrastructure;
using Xunit;

namespace Todo.Api.Tests.Integration;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/diagnostics/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Todo.Api is running");
    }

    [Fact]
    public async Task GetSelfTest_ShouldReturnTestResults()
    {
        // Act
        var response = await _client.GetAsync("/api/diagnostics/self-test");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("ALL TESTS PASSED");
    }

    [Fact]
    public async Task GetCategories_ShouldReturnCategories()
    {
        // Act
        var response = await _client.GetAsync("/api/categories");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateCategory_ShouldReturnCreated()
    {
        // Arrange
        var newCategory = new CreateCategoryDto("Integration Test", "#123456");

        // Act
        var response = await _client.PostAsJsonAsync("/api/categories", newCategory);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Integration Test");
    }

    [Fact]
    public async Task GetTasks_ShouldReturnTasks()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateTask_ShouldReturnCreated()
    {
        // Arrange - First create a category
        var categoryResponse = await _client.PostAsJsonAsync("/api/categories", 
            new CreateCategoryDto("Test Category", "#FF0000"));
        var categoryContent = await categoryResponse.Content.ReadAsStringAsync();
        var categoryJson = JsonDocument.Parse(categoryContent);
        var categoryId = categoryJson.RootElement.GetProperty("id").GetGuid();

        var newTask = new CreateTaskDto(
            "Integration Test Task",
            "Test Description",
            categoryId,
            "High",
            DateTime.UtcNow.AddDays(7));

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", newTask);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Integration Test Task");
    }

    [Fact]
    public async Task MarkTaskDone_ShouldUpdateTask()
    {
        // Arrange - Create category and task
        var categoryResponse = await _client.PostAsJsonAsync("/api/categories", 
            new CreateCategoryDto("Test", "#000000"));
        var categoryContent = await categoryResponse.Content.ReadAsStringAsync();
        var categoryJson = JsonDocument.Parse(categoryContent);
        var categoryId = categoryJson.RootElement.GetProperty("id").GetGuid();

        var taskResponse = await _client.PostAsJsonAsync("/api/tasks", 
            new CreateTaskDto("Task to Complete", "Desc", categoryId, "Low", null));
        var taskContent = await taskResponse.Content.ReadAsStringAsync();
        var taskJson = JsonDocument.Parse(taskContent);
        var taskId = taskJson.RootElement.GetProperty("id").GetGuid();

        // Act
        var response = await _client.PutAsync($"/api/tasks/{taskId}/done", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Done");
    }

    [Fact]
    public async Task GetTasks_WithFilters_ShouldReturnFilteredResults()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks?status=Todo&sort=priority");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteTask_ShouldReturnNoContent()
    {
        // Arrange - Create category and task
        var categoryResponse = await _client.PostAsJsonAsync("/api/categories", 
            new CreateCategoryDto("Test", "#000000"));
        var categoryContent = await categoryResponse.Content.ReadAsStringAsync();
        var categoryJson = JsonDocument.Parse(categoryContent);
        var categoryId = categoryJson.RootElement.GetProperty("id").GetGuid();

        var taskResponse = await _client.PostAsJsonAsync("/api/tasks", 
            new CreateTaskDto("Task to Delete", "Desc", categoryId, "Low", null));
        var taskContent = await taskResponse.Content.ReadAsStringAsync();
        var taskJson = JsonDocument.Parse(taskContent);
        var taskId = taskJson.RootElement.GetProperty("id").GetGuid();

        // Act
        var response = await _client.DeleteAsync($"/api/tasks/{taskId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task GetTaskComments_WhenTaskExists_ShouldReturnComments()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var category = new Category("Test Category", "#FF0000");
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        var task = new TodoTask("Test Task", "Test Description", category.Id, Priority.High);
        await context.Tasks.AddAsync(task);
        await context.SaveChangesAsync();

        var comment1 = new TaskComment(task.Id, "John Doe", "First comment");
        var comment2 = new TaskComment(task.Id, "Jane Smith", "Second comment");
        await context.Comments.AddRangeAsync(comment1, comment2);
        await context.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync($"/api/tasks/{task.Id}/comments");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var comments = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        comments.Should().HaveCount(2);
        comments![0].GetProperty("author").GetString().Should().Be("John Doe");
        comments[1].GetProperty("author").GetString().Should().Be("Jane Smith");
    }

    [Fact]
    public async Task GetTaskComments_WhenTaskDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentTaskId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/tasks/{nonExistentTaskId}/comments");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AddTaskComment_WithValidData_ShouldCreateComment()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var category = new Category("Test Category", "#FF0000");
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        var task = new TodoTask("Test Task", "Test Description", category.Id, Priority.High);
        await context.Tasks.AddAsync(task);
        await context.SaveChangesAsync();

        var commentDto = new { Author = "John Doe", Message = "This is a test comment" };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/tasks/{task.Id}/comments", commentDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("author").GetString().Should().Be("John Doe");
        result.GetProperty("message").GetString().Should().Be("This is a test comment");
        result.GetProperty("taskId").GetGuid().Should().Be(task.Id);

        // Verify in database
        var savedComment = await context.Comments.FirstOrDefaultAsync(c => c.TaskId == task.Id);
        savedComment.Should().NotBeNull();
        savedComment!.Author.Should().Be("John Doe");
        savedComment.Message.Should().Be("This is a test comment");
    }

    [Fact]
    public async Task AddTaskComment_WhenTaskDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentTaskId = Guid.NewGuid();
        var commentDto = new { Author = "John Doe", Message = "This is a test comment" };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/tasks/{nonExistentTaskId}/comments", commentDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AddTaskComment_WithEmptyAuthor_ShouldReturnBadRequest()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var category = new Category("Test Category", "#FF0000");
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        var task = new TodoTask("Test Task", "Test Description", category.Id, Priority.High);
        await context.Tasks.AddAsync(task);
        await context.SaveChangesAsync();

        var commentDto = new { Author = "", Message = "This is a test comment" };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/tasks/{task.Id}/comments", commentDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task AddTaskComment_WithEmptyMessage_ShouldReturnBadRequest()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var category = new Category("Test Category", "#FF0000");
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        var task = new TodoTask("Test Task", "Test Description", category.Id, Priority.High);
        await context.Tasks.AddAsync(task);
        await context.SaveChangesAsync();

        var commentDto = new { Author = "John Doe", Message = "" };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/tasks/{task.Id}/comments", commentDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}

