using FluentAssertions;
using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Enums;
using Xunit;
using TaskStatus = Todo.Api.Domain.Enums.TaskStatus;

namespace Todo.Api.Tests.Domain.Entities;

public class TodoTaskTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateTask()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var dueDate = DateTime.UtcNow.AddDays(7);

        // Act
        var task = new TodoTask("Test Task", "Description", categoryId, Priority.High, dueDate);

        // Assert
        task.Title.Should().Be("Test Task");
        task.Description.Should().Be("Description");
        task.CategoryId.Should().Be(categoryId);
        task.PriorityScore.Value.Should().Be(2);
        task.DueDate.Should().Be(dueDate);
        task.Status.Should().Be(TaskStatus.Todo);
        task.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Title_WhenSetToEmpty_ShouldThrowArgumentException()
    {
        // Arrange
        var task = new TodoTask();

        // Act
        Action act = () => task.Title = "";

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Task title cannot be empty*");
    }

    [Fact]
    public void Title_WhenTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var task = new TodoTask();
        var longTitle = new string('A', 201);

        // Act
        Action act = () => task.Title = longTitle;

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Task title cannot exceed 200 characters*");
    }

    [Fact]
    public void MarkDone_ShouldChangeStatusToDone()
    {
        // Arrange
        var task = new TodoTask("Test", "Desc", Guid.NewGuid(), Priority.Low);
        var originalUpdatedAt = task.UpdatedAt;
        Thread.Sleep(10);

        // Act
        task.MarkDone();

        // Assert
        task.Status.Should().Be(TaskStatus.Done);
        task.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public void ChangeStatus_ShouldUpdateStatus()
    {
        // Arrange
        var task = new TodoTask("Test", "Desc", Guid.NewGuid(), Priority.Low);
        var originalUpdatedAt = task.UpdatedAt;
        Thread.Sleep(10);

        // Act
        task.ChangeStatus(TaskStatus.InProgress);

        // Assert
        task.Status.Should().Be(TaskStatus.InProgress);
        task.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public void GetDebug_ShouldReturnFormattedString()
    {
        // Arrange
        var dueDate = new DateTime(2026, 1, 15);
        var task = new TodoTask("Test Task", "Desc", Guid.NewGuid(), Priority.Critical, dueDate);

        // Act
        var debug = task.GetDebug();

        // Assert
        debug.Should().Contain("TodoTask");
        debug.Should().Contain("Test Task");
        debug.Should().Contain("Todo");
        debug.Should().Contain("Critical");
        debug.Should().Contain("2026-01-15");
    }

    [Fact]
    public void DefaultConstructor_ShouldCreateTaskWithDefaults()
    {
        // Arrange & Act
        var task = new TodoTask();
        task.Title = "Test";

        // Assert
        task.Status.Should().Be(TaskStatus.Todo);
        task.PriorityScore.Value.Should().Be(0);
        task.Description.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_WithoutDueDate_ShouldHaveNullDueDate()
    {
        // Arrange & Act
        var task = new TodoTask("Test", "Desc", Guid.NewGuid(), Priority.Medium);

        // Assert
        task.DueDate.Should().BeNull();
    }

    [Fact]
    public void PriorityScore_CanBeChanged()
    {
        // Arrange
        var task = new TodoTask("Test", "Desc", Guid.NewGuid(), Priority.Low);

        // Act
        task.PriorityScore = new Todo.Api.Domain.ValueObjects.TaskPriority(Priority.Critical);

        // Assert
        task.PriorityScore.Value.Should().Be(3);
    }
}

