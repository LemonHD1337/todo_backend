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

