using Todo.Api.Domain.Abstractions;

namespace Todo.Api.Domain.Entities;

public class TaskComment : BaseEntity
{
    private string _author = string.Empty;
    private string _message = string.Empty;

    public Guid TaskId { get; set; }
    public TodoTask? Task { get; set; }

    public string Author
    {
        get => _author;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Author cannot be empty", nameof(value));
            
            if (value.Length > 100)
                throw new ArgumentException("Author cannot exceed 100 characters", nameof(value));
            
            _author = value;
        }
    }

    public string Message
    {
        get => _message;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Message cannot be empty", nameof(value));
            
            if (value.Length > 1000)
                throw new ArgumentException("Message cannot exceed 1000 characters", nameof(value));
            
            _message = value;
        }
    }

    public TaskComment()
    {
    }

    public TaskComment(Guid taskId, string author, string message)
    {
        TaskId = taskId;
        Author = author;
        Message = message;
    }

    public override string GetDebug()
    {
        return $"TaskComment[Id={Id}, TaskId={TaskId}, Author={Author}, Message={Message.Substring(0, Math.Min(50, Message.Length))}..., CreatedAt={CreatedAt:yyyy-MM-dd HH:mm:ss}]";
    }
}

