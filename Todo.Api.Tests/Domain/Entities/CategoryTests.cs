using FluentAssertions;
using Todo.Api.Domain.Entities;
using Xunit;

namespace Todo.Api.Tests.Domain.Entities;

public class CategoryTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateCategory()
    {
        // Arrange & Act
        var category = new Category("Work", "#FF5733");

        // Assert
        category.Name.Should().Be("Work");
        category.Color.Should().Be("#FF5733");
        category.Id.Should().NotBeEmpty();
        category.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        category.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Name_WhenSetToEmpty_ShouldThrowArgumentException()
    {
        // Arrange
        var category = new Category();

        // Act
        Action act = () => category.Name = "";

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Category name cannot be empty*");
    }

    [Fact]
    public void Name_WhenSetToWhitespace_ShouldThrowArgumentException()
    {
        // Arrange
        var category = new Category();

        // Act
        Action act = () => category.Name = "   ";

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Category name cannot be empty*");
    }

    [Fact]
    public void Name_WhenTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var category = new Category();
        var longName = new string('A', 101);

        // Act
        Action act = () => category.Name = longName;

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Category name cannot exceed 100 characters*");
    }

    [Fact]
    public void Name_WithValidValue_ShouldSetSuccessfully()
    {
        // Arrange
        var category = new Category();

        // Act
        category.Name = "Personal";

        // Assert
        category.Name.Should().Be("Personal");
    }

    [Fact]
    public void GetDebug_ShouldReturnFormattedString()
    {
        // Arrange
        var category = new Category("Test", "#000000");

        // Act
        var debug = category.GetDebug();

        // Assert
        debug.Should().Contain("Category");
        debug.Should().Contain("Test");
        debug.Should().Contain("#000000");
        debug.Should().Contain(category.Id.ToString());
    }

    [Fact]
    public void UpdateTimestamp_ShouldUpdateUpdatedAt()
    {
        // Arrange
        var category = new Category("Test", "#000000");
        var originalUpdatedAt = category.UpdatedAt;
        Thread.Sleep(10);

        // Act
        category.UpdateTimestamp();

        // Assert
        category.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public void DefaultConstructor_ShouldCreateCategoryWithDefaultColor()
    {
        // Arrange & Act
        var category = new Category();
        category.Name = "Test";

        // Assert
        category.Color.Should().Be("#808080");
    }
}

