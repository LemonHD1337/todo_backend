using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Enums;
using Todo.Api.Domain.Interfaces;
using Todo.Api.Domain.ValueObjects;
using Todo.Api.Infrastructure;
using Todo.Api.Realtime;

namespace Todo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly IRepository<TodoTask> _repository;
    private readonly AppDbContext _context;
    private readonly IHubContext<TasksHub> _hubContext;
    private readonly ILogger<TasksController> _logger;

    public TasksController(
        IRepository<TodoTask> repository,
        AppDbContext context,
        IHubContext<TasksHub> hubContext,
        ILogger<TasksController> logger)
    {
        _repository = repository;
        _context = context;
        _hubContext = hubContext;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetTasks(
        [FromQuery] Guid? categoryId,
        [FromQuery] int? minPriority,
        [FromQuery] Domain.Enums.TaskStatus? status,
        [FromQuery] string? sort)
    {
        var query = _context.Tasks.Include(t => t.Category).AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == categoryId.Value);
        }

        if (minPriority.HasValue)
        {
            query = query.Where(t => t.PriorityScore.Value >= minPriority.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        query = sort?.ToLower() switch
        {
            "priority" => query.OrderByDescending(t => t.PriorityScore.Value),
            "due" => query.OrderBy(t => t.DueDate ?? DateTime.MaxValue),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        var tasks = await query.ToListAsync();

        var result = tasks.Select(t => new
        {
            t.Id,
            t.Title,
            t.Description,
            t.DueDate,
            Status = t.Status.ToString(),
            Priority = t.PriorityScore.ToPriority().ToString(),
            PriorityValue = t.PriorityScore.Value,
            t.CategoryId,
            CategoryName = t.Category?.Name,
            CategoryColor = t.Category?.Color,
            t.CreatedAt,
            t.UpdatedAt
        });

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<object>> CreateTask([FromBody] CreateTaskDto dto)
    {
        var priority = Enum.Parse<Priority>(dto.Priority, true);
        
        var task = new TodoTask(
            dto.Title,
            dto.Description ?? string.Empty,
            dto.CategoryId,
            priority,
            dto.DueDate
        );

        await _repository.AddAsync(task);
        
        var category = await _context.Categories.FindAsync(dto.CategoryId);

        var result = new
        {
            task.Id,
            task.Title,
            task.Description,
            task.DueDate,
            Status = task.Status.ToString(),
            Priority = task.PriorityScore.ToPriority().ToString(),
            PriorityValue = task.PriorityScore.Value,
            task.CategoryId,
            CategoryName = category?.Name,
            CategoryColor = category?.Color,
            task.CreatedAt,
            task.UpdatedAt
        };

        await _hubContext.Clients.All.SendAsync("TaskCreated", result);
        _logger.LogInformation("Task created: {TaskId}", task.Id);

        return CreatedAtAction(nameof(GetTasks), new { id = task.Id }, result);
    }

    [HttpPut("{id}/done")]
    public async Task<ActionResult<object>> MarkTaskDone(Guid id)
    {
        var task = await _context.Tasks.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
        if (task == null)
            throw new KeyNotFoundException($"Task with id {id} not found");

        task.MarkDone();
        await _repository.UpdateAsync(task);

        var result = new
        {
            task.Id,
            task.Title,
            task.Description,
            task.DueDate,
            Status = task.Status.ToString(),
            Priority = task.PriorityScore.ToPriority().ToString(),
            PriorityValue = task.PriorityScore.Value,
            task.CategoryId,
            CategoryName = task.Category?.Name,
            CategoryColor = task.Category?.Color,
            task.CreatedAt,
            task.UpdatedAt
        };

        await _hubContext.Clients.All.SendAsync("TaskUpdated", result);
        _logger.LogInformation("Task marked as done: {TaskId}", task.Id);

        return Ok(result);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<object>> ChangeTaskStatus(Guid id, [FromBody] ChangeStatusDto dto)
    {
        var task = await _context.Tasks.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
        if (task == null)
            throw new KeyNotFoundException($"Task with id {id} not found");

        var newStatus = Enum.Parse<Domain.Enums.TaskStatus>(dto.Status, true);
        task.ChangeStatus(newStatus);
        await _repository.UpdateAsync(task);

        var result = new
        {
            task.Id,
            task.Title,
            task.Description,
            task.DueDate,
            Status = task.Status.ToString(),
            Priority = task.PriorityScore.ToPriority().ToString(),
            PriorityValue = task.PriorityScore.Value,
            task.CategoryId,
            CategoryName = task.Category?.Name,
            CategoryColor = task.Category?.Color,
            task.CreatedAt,
            task.UpdatedAt
        };

        await _hubContext.Clients.All.SendAsync("TaskUpdated", result);
        _logger.LogInformation("Task status changed: {TaskId} -> {Status}", task.Id, newStatus);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTask(Guid id)
    {
        await _repository.RemoveAsync(id);

        await _hubContext.Clients.All.SendAsync("TaskDeleted", new { id });
        _logger.LogInformation("Task deleted: {TaskId}", id);

        return NoContent();
    }

    // Task Comments
    [HttpGet("{taskId}/comments")]
    public async Task<ActionResult<IEnumerable<object>>> GetTaskComments(Guid taskId)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null)
            return NotFound(new { message = $"Task with id {taskId} not found" });

        var comments = await _context.Comments
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        var result = comments.Select(c => new
        {
            c.Id,
            c.TaskId,
            c.Author,
            c.Message,
            c.CreatedAt
        });

        return Ok(result);
    }

    [HttpPost("{taskId}/comments")]
    public async Task<ActionResult<object>> AddTaskComment(Guid taskId, [FromBody] AddCommentDto dto)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null)
            return NotFound(new { message = $"Task with id {taskId} not found" });

        var comment = new TaskComment(taskId, dto.Author, dto.Message);
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();

        var result = new
        {
            comment.Id,
            comment.TaskId,
            comment.Author,
            comment.Message,
            comment.CreatedAt
        };

        // Broadcast to task-specific group
        await _hubContext.Clients.Group($"task-{taskId}").SendAsync("CommentAdded", result);
        _logger.LogInformation("Comment added to task {TaskId} by {Author}", taskId, dto.Author);

        return CreatedAtAction(nameof(GetTaskComments), new { taskId }, result);
    }
}

public record CreateTaskDto(
    string Title,
    string? Description,
    Guid CategoryId,
    string Priority,
    DateTime? DueDate);

public record ChangeStatusDto(string Status);

public record AddCommentDto(string Author, string Message);

