using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Todo.Api.Controllers;
using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Enums;
using Todo.Api.Domain.Interfaces;
using Todo.Api.Infrastructure;
using Todo.Api.Realtime;
using Xunit;
using TaskStatus = Todo.Api.Domain.Enums.TaskStatus;

namespace Todo.Api.Tests.Controllers;

public class TasksControllerTests : IDisposable
{
    private readonly Mock<IRepository<TodoTask>> _repositoryMock;
    private readonly AppDbContext _context;
    private readonly Mock<IHubContext<TasksHub>> _hubContextMock;
    private readonly Mock<ILogger<TasksController>> _loggerMock;
    private readonly TasksController _controller;

    public TasksControllerTests()
    {
        _repositoryMock = new Mock<IRepository<TodoTask>>();
        
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options);
        
        _hubContextMock = new Mock<IHubContext<TasksHub>>();
        _loggerMock = new Mock<ILogger<TasksController>>();
        
        var clientsMock = new Mock<IHubClients>();
        var clientProxyMock = new Mock<IClientProxy>();
        clientsMock.Setup(c => c.All).Returns(clientProxyMock.Object);
        _hubContextMock.Setup(h => h.Clients).Returns(clientsMock.Object);

        _controller = new TasksController(
            _repositoryMock.Object,
            _context,
            _hubContextMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetTasks_ShouldReturnAllTasks()
    {
        // Arrange
        var category = new Category("Work", "#FF0000");
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        var task = new TodoTask("Test Task", "Description", category.Id, Priority.High);
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetTasks(null, null, null, null);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var tasks = okResult.Value as IEnumerable<object>;
        tasks.Should().NotBeNull();
        tasks.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public async Task GetTasks_WithCategoryFilter_ShouldReturnFilteredTasks()
    {
        // Arrange
        var category1 = new Category("Work", "#FF0000");
        var category2 = new Category("Home", "#00FF00");
        await _context.Categories.AddRangeAsync(category1, category2);
        await _context.SaveChangesAsync();

        var task1 = new TodoTask("Work Task", "Desc", category1.Id, Priority.High);
        var task2 = new TodoTask("Home Task", "Desc", category2.Id, Priority.Low);
        await _context.Tasks.AddRangeAsync(task1, task2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetTasks(category1.Id, null, null, null);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var tasks = okResult.Value as IEnumerable<object>;
        tasks.Should().NotBeNull();
        tasks.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetTasks_WithStatusFilter_ShouldReturnFilteredTasks()
    {
        // Arrange
        var category = new Category("Work", "#FF0000");
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        var task1 = new TodoTask("Task 1", "Desc", category.Id, Priority.High);
        var task2 = new TodoTask("Task 2", "Desc", category.Id, Priority.Low);
        task2.MarkDone();
        
        await _context.Tasks.AddRangeAsync(task1, task2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetTasks(null, null, TaskStatus.Todo, null);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var tasks = okResult.Value as IEnumerable<object>;
        tasks.Should().NotBeNull();
        tasks.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateTask_WithValidData_ShouldReturnCreatedTask()
    {
        // Arrange
        var category = new Category("Work", "#FF0000");
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        var dto = new CreateTaskDto(
            "New Task",
            "Description",
            category.Id,
            "High",
            DateTime.UtcNow.AddDays(7));

        TodoTask? capturedTask = null;
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<TodoTask>()))
            .Callback<TodoTask>(t => capturedTask = t)
            .ReturnsAsync((TodoTask t) => t);

        // Act
        var result = await _controller.CreateTask(dto);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        capturedTask.Should().NotBeNull();
        capturedTask!.Title.Should().Be("New Task");
        capturedTask.PriorityScore.Value.Should().Be(2);
    }

    [Fact]
    public async Task MarkTaskDone_WithExistingTask_ShouldUpdateStatus()
    {
        // Arrange
        var category = new Category("Work", "#FF0000");
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        var task = new TodoTask("Test", "Desc", category.Id, Priority.Low);
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();

        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<TodoTask>()))
            .ReturnsAsync((TodoTask t) => t);

        // Act
        var result = await _controller.MarkTaskDone(task.Id);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        
        var updatedTask = await _context.Tasks.FindAsync(task.Id);
        updatedTask!.Status.Should().Be(TaskStatus.Done);
    }

    [Fact]
    public async Task MarkTaskDone_WithNonExistingTask_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        Func<Task> act = async () => await _controller.MarkTaskDone(nonExistingId);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}

