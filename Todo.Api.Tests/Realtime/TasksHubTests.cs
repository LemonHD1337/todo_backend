using FluentAssertions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using Todo.Api.Realtime;
using Xunit;

namespace Todo.Api.Tests.Realtime;

public class TasksHubTests
{
    private readonly Mock<ILogger<TasksHub>> _loggerMock;
    private readonly TasksHub _hub;
    private readonly Mock<HubCallerContext> _contextMock;
    private readonly Mock<IHubCallerClients> _clientsMock;
    private readonly Mock<IClientProxy> _clientProxyMock;
    private readonly Mock<IGroupManager> _groupManagerMock;

    public TasksHubTests()
    {
        _loggerMock = new Mock<ILogger<TasksHub>>();
        _hub = new TasksHub(_loggerMock.Object);
        
        _contextMock = new Mock<HubCallerContext>();
        _contextMock.Setup(c => c.ConnectionId).Returns("test-connection-id");
        
        _clientsMock = new Mock<IHubCallerClients>();
        _clientProxyMock = new Mock<IClientProxy>();
        _groupManagerMock = new Mock<IGroupManager>();
        
        _clientsMock.Setup(c => c.All).Returns(_clientProxyMock.Object);
        _clientsMock.Setup(c => c.Group(It.IsAny<string>())).Returns(_clientProxyMock.Object);
        
        // Use reflection to set the Context and Clients properties
        var contextProperty = typeof(Hub).GetProperty("Context");
        contextProperty!.SetValue(_hub, _contextMock.Object);
        
        var clientsProperty = typeof(Hub).GetProperty("Clients");
        clientsProperty!.SetValue(_hub, _clientsMock.Object);
        
        var groupsProperty = typeof(Hub).GetProperty("Groups");
        groupsProperty!.SetValue(_hub, _groupManagerMock.Object);
    }

    [Fact]
    public async Task SubscribeCategory_ShouldAddToGroup()
    {
        // Arrange
        var categoryId = "test-category-id";

        // Act
        await _hub.SubscribeCategory(categoryId);

        // Assert
        _groupManagerMock.Verify(
            g => g.AddToGroupAsync("test-connection-id", $"category_{categoryId}", default),
            Times.Once);
    }

    [Fact]
    public async Task UnsubscribeCategory_ShouldRemoveFromGroup()
    {
        // Arrange
        var categoryId = "test-category-id";

        // Act
        await _hub.UnsubscribeCategory(categoryId);

        // Assert
        _groupManagerMock.Verify(
            g => g.RemoveFromGroupAsync("test-connection-id", $"category_{categoryId}", default),
            Times.Once);
    }

    [Fact]
    public async Task SendGlobalMessage_WithValidData_ShouldBroadcastToAll()
    {
        // Arrange
        var author = "John Doe";
        var message = "Hello, world!";

        // Act
        await _hub.SendGlobalMessage(author, message);

        // Assert
        _clientProxyMock.Verify(
            c => c.SendCoreAsync(
                "GlobalMessageReceived",
                It.Is<object[]>(o => o.Length == 1),
                default),
            Times.Once);
    }

    [Fact]
    public async Task SendGlobalMessage_WithEmptyAuthor_ShouldThrowException()
    {
        // Arrange
        var author = "";
        var message = "Hello, world!";

        // Act & Assert
        var act = async () => await _hub.SendGlobalMessage(author, message);
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Author cannot be empty*");
    }

    [Fact]
    public async Task SendGlobalMessage_WithEmptyMessage_ShouldThrowException()
    {
        // Arrange
        var author = "John Doe";
        var message = "";

        // Act & Assert
        var act = async () => await _hub.SendGlobalMessage(author, message);
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Message cannot be empty*");
    }

    [Fact]
    public async Task JoinTask_ShouldAddToTaskGroup()
    {
        // Arrange
        var taskId = "test-task-id";

        // Act
        await _hub.JoinTask(taskId);

        // Assert
        _groupManagerMock.Verify(
            g => g.AddToGroupAsync("test-connection-id", $"task-{taskId}", default),
            Times.Once);
    }

    [Fact]
    public async Task LeaveTask_ShouldRemoveFromTaskGroup()
    {
        // Arrange
        var taskId = "test-task-id";

        // Act
        await _hub.LeaveTask(taskId);

        // Assert
        _groupManagerMock.Verify(
            g => g.RemoveFromGroupAsync("test-connection-id", $"task-{taskId}", default),
            Times.Once);
    }

    [Fact]
    public async Task OnConnectedAsync_ShouldLogConnection()
    {
        // Act
        await _hub.OnConnectedAsync();

        // Assert - verify that logger was called (we can't easily verify the exact message)
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}

