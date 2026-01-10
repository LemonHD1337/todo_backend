using Microsoft.AspNetCore.SignalR;

namespace Todo.Api.Realtime;

public class TasksHub : Hub
{
    private readonly ILogger<TasksHub> _logger;

    public TasksHub(ILogger<TasksHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Client disconnected: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SubscribeCategory(string categoryId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"category_{categoryId}");
        _logger.LogInformation("Client {ConnectionId} subscribed to category {CategoryId}", 
            Context.ConnectionId, categoryId);
    }

    public async Task UnsubscribeCategory(string categoryId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"category_{categoryId}");
        _logger.LogInformation("Client {ConnectionId} unsubscribed from category {CategoryId}",
            Context.ConnectionId, categoryId);
    }

    // Global Chat
    public async Task SendGlobalMessage(string author, string message)
    {
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty", nameof(author));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be empty", nameof(message));

        var messageData = new
        {
            Author = author,
            Message = message,
            CreatedAt = DateTime.UtcNow
        };

        await Clients.All.SendAsync("GlobalMessageReceived", messageData);
        _logger.LogInformation("Global message sent by {Author}", author);
    }

    // Task-specific Chat (Comments)
    public async Task JoinTask(string taskId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"task-{taskId}");
        _logger.LogInformation("Client {ConnectionId} joined task {TaskId}",
            Context.ConnectionId, taskId);
    }

    public async Task LeaveTask(string taskId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"task-{taskId}");
        _logger.LogInformation("Client {ConnectionId} left task {TaskId}",
            Context.ConnectionId, taskId);
    }
}

