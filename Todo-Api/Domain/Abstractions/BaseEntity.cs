namespace Todo.Api.Domain.Abstractions;

public abstract class BaseEntity
{
    private Guid _id;

    public Guid Id
    {
        get => _id;
        protected set => _id = value;
    }

    public DateTime CreatedAt { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }

    protected BaseEntity()
    {
        _id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateTimestamp()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    public abstract string GetDebug();
}

