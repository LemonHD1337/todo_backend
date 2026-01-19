using Todo.Api.Domain.Abstractions;

namespace Todo.Api.Domain.Entities;

public class Category : BaseEntity
{
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Category name cannot be empty", nameof(value));

            if (value.Length > 100)
                throw new ArgumentException("Category name cannot exceed 100 characters", nameof(value));

            _name = value;
        }
    }

    public Category()
    {
    }

    public Category(string name)
    {
        Name = name;
    }

    public override string GetDebug()
    {
        return $"Category[Id={Id}, Name={Name}]";
    }
}

