using Todo.Api.Domain.Abstractions;
using Todo.Api.Domain.Enums;
using Todo.Api.Domain.ValueObjects;

namespace Todo.Api.Domain.Entities;

public class TodoTask : BaseEntity
{
    private string _title = string.Empty;

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Task title cannot be empty", nameof(value));
            
            if (value.Length > 200)
                throw new ArgumentException("Task title cannot exceed 200 characters", nameof(value));
            
            _title = value;
        }
    }

    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Todo;
    public TaskPriority PriorityScore { get; set; } = new TaskPriority(Priority.Low);
    
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    public TodoTask()
    {
    }

    public TodoTask(string title, string description, Guid categoryId, Priority priority, DateTime? dueDate = null)
    {
        Title = title;
        Description = description;
        CategoryId = categoryId;
        PriorityScore = new TaskPriority(priority);
        DueDate = dueDate;
        Status = Enums.TaskStatus.Todo;
    }

    public void MarkDone()
    {
        Status = Enums.TaskStatus.Done;
        UpdateTimestamp();
    }

    public void ChangeStatus(Enums.TaskStatus newStatus)
    {
        Status = newStatus;
        UpdateTimestamp();
    }

    public override string GetDebug()
    {
        return $"TodoTask[Id={Id}, Title={Title}, Status={Status}, Priority={PriorityScore}, DueDate={DueDate?.ToString("yyyy-MM-dd") ?? "None"}]";
    }
}

