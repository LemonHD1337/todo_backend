using Todo.Api.Domain.Enums;

namespace Todo.Api.Domain.ValueObjects;

public class TaskPriority
{
    public int Value { get; private set; }

    public TaskPriority(int value)
    {
        if (value < 0 || value > 3)
            throw new ArgumentException("Priority value must be between 0 and 3", nameof(value));
        
        Value = value;
    }

    public TaskPriority(Priority priority)
    {
        Value = (int)priority;
    }

    public Priority ToPriority()
    {
        return (Priority)Value;
    }

    public static bool operator <(TaskPriority a, TaskPriority b)
    {
        return a.Value < b.Value;
    }

    public static bool operator >(TaskPriority a, TaskPriority b)
    {
        return a.Value > b.Value;
    }

    public static bool operator <=(TaskPriority a, TaskPriority b)
    {
        return a.Value <= b.Value;
    }

    public static bool operator >=(TaskPriority a, TaskPriority b)
    {
        return a.Value >= b.Value;
    }

    public override string ToString()
    {
        return ToPriority().ToString();
    }
}

