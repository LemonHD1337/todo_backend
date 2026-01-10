using FluentAssertions;
using Todo.Api.Domain.Enums;
using Todo.Api.Domain.ValueObjects;
using Xunit;

namespace Todo.Api.Tests.Domain.ValueObjects;

public class TaskPriorityTests
{
    [Fact]
    public void Constructor_WithValidValue_ShouldCreateInstance()
    {
        // Arrange & Act
        var priority = new TaskPriority(2);

        // Assert
        priority.Value.Should().Be(2);
    }

    [Fact]
    public void Constructor_WithPriorityEnum_ShouldCreateInstance()
    {
        // Arrange & Act
        var priority = new TaskPriority(Priority.High);

        // Assert
        priority.Value.Should().Be(2);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(10)]
    public void Constructor_WithInvalidValue_ShouldThrowArgumentException(int invalidValue)
    {
        // Arrange & Act
        Action act = () => new TaskPriority(invalidValue);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Priority value must be between 0 and 3*");
    }

    [Fact]
    public void ToPriority_ShouldReturnCorrectEnum()
    {
        // Arrange
        var priority = new TaskPriority(Priority.Critical);

        // Act
        var result = priority.ToPriority();

        // Assert
        result.Should().Be(Priority.Critical);
    }

    [Fact]
    public void OperatorPlus_ShouldAddValues()
    {
        // Arrange
        var low = new TaskPriority(Priority.Low);
        var medium = new TaskPriority(Priority.Medium);

        // Act
        var result = low + medium;

        // Assert
        result.Value.Should().Be(1);
    }

    [Fact]
    public void OperatorPlus_ShouldCapAt3()
    {
        // Arrange
        var critical1 = new TaskPriority(Priority.Critical);
        var critical2 = new TaskPriority(Priority.Critical);

        // Act
        var result = critical1 + critical2;

        // Assert
        result.Value.Should().Be(3);
    }

    [Fact]
    public void OperatorLessThan_ShouldCompareCorrectly()
    {
        // Arrange
        var low = new TaskPriority(Priority.Low);
        var high = new TaskPriority(Priority.High);

        // Act
        var result = low < high;

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void OperatorGreaterThan_ShouldCompareCorrectly()
    {
        // Arrange
        var high = new TaskPriority(Priority.High);
        var low = new TaskPriority(Priority.Low);

        // Act
        var result = high > low;

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void OperatorLessThanOrEqual_ShouldCompareCorrectly()
    {
        // Arrange
        var low = new TaskPriority(Priority.Low);
        var medium = new TaskPriority(Priority.Medium);
        var alsoLow = new TaskPriority(Priority.Low);

        // Act & Assert
        (low <= medium).Should().BeTrue();
        (low <= alsoLow).Should().BeTrue();
    }

    [Fact]
    public void OperatorGreaterThanOrEqual_ShouldCompareCorrectly()
    {
        // Arrange
        var high = new TaskPriority(Priority.High);
        var low = new TaskPriority(Priority.Low);
        var alsoHigh = new TaskPriority(Priority.High);

        // Act & Assert
        (high >= low).Should().BeTrue();
        (high >= alsoHigh).Should().BeTrue();
    }

    [Fact]
    public void ToString_ShouldReturnPriorityName()
    {
        // Arrange
        var priority = new TaskPriority(Priority.Medium);

        // Act
        var result = priority.ToString();

        // Assert
        result.Should().Be("Medium");
    }
}

