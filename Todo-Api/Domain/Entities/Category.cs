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

    public string Color { get; set; } = "#808080";

    public Category()
    {
    }

    public Category(string name, string color)
    {
        Name = name;
        Color = color;
    }

    public override string GetDebug()
    {
        return $"Category[Id={Id}, Name={Name}, Color={Color}]";
    }
}

