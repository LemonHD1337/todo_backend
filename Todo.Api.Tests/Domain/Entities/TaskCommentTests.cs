using FluentAssertions;
using Todo.Api.Domain.Entities;
using Xunit;

namespace Todo.Api.Tests.Domain.Entities;

public class TaskCommentTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateComment()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var author = "John Doe";
        var message = "This is a test comment";

        // Act
        var comment = new TaskComment(taskId, author, message);

        // Assert
        comment.TaskId.Should().Be(taskId);
        comment.Author.Should().Be(author);
        comment.Message.Should().Be(message);
        comment.Id.Should().NotBeEmpty();
        comment.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Author_WhenEmpty_ShouldThrowException()
    {
        // Arrange
        var comment = new TaskComment();

        // Act & Assert
        var act = () => comment.Author = "";
        act.Should().Throw<ArgumentException>()
            .WithMessage("Author cannot be empty*");
    }

    [Fact]
    public void Author_WhenWhitespace_ShouldThrowException()
    {
        // Arrange
        var comment = new TaskComment();

        // Act & Assert
        var act = () => comment.Author = "   ";
        act.Should().Throw<ArgumentException>()
            .WithMessage("Author cannot be empty*");
    }

    [Fact]
    public void Author_WhenTooLong_ShouldThrowException()
    {
        // Arrange
        var comment = new TaskComment();
        var longAuthor = new string('A', 101);

        // Act & Assert
        var act = () => comment.Author = longAuthor;
        act.Should().Throw<ArgumentException>()
            .WithMessage("Author cannot exceed 100 characters*");
    }

    [Fact]
    public void Message_WhenEmpty_ShouldThrowException()
    {
        // Arrange
        var comment = new TaskComment();

        // Act & Assert
        var act = () => comment.Message = "";
        act.Should().Throw<ArgumentException>()
            .WithMessage("Message cannot be empty*");
    }

    [Fact]
    public void Message_WhenWhitespace_ShouldThrowException()
    {
        // Arrange
        var comment = new TaskComment();

        // Act & Assert
        var act = () => comment.Message = "   ";
        act.Should().Throw<ArgumentException>()
            .WithMessage("Message cannot be empty*");
    }

    [Fact]
    public void Message_WhenTooLong_ShouldThrowException()
    {
        // Arrange
        var comment = new TaskComment();
        var longMessage = new string('A', 1001);

        // Act & Assert
        var act = () => comment.Message = longMessage;
        act.Should().Throw<ArgumentException>()
            .WithMessage("Message cannot exceed 1000 characters*");
    }

    [Fact]
    public void GetDebug_ShouldReturnFormattedString()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var comment = new TaskComment(taskId, "John Doe", "This is a test comment with some longer text");

        // Act
        var debug = comment.GetDebug();

        // Assert
        debug.Should().Contain("TaskComment");
        debug.Should().Contain(taskId.ToString());
        debug.Should().Contain("John Doe");
        debug.Should().Contain("This is a test comment");
    }

    [Fact]
    public void DefaultConstructor_ShouldCreateCommentWithDefaults()
    {
        // Arrange & Act
        var comment = new TaskComment();
        comment.Author = "Test";
        comment.Message = "Test message";

        // Assert
        comment.Id.Should().NotBeEmpty();
        comment.TaskId.Should().BeEmpty();
        comment.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Author_WithValidValue_ShouldSetProperty()
    {
        // Arrange
        var comment = new TaskComment();

        // Act
        comment.Author = "Jane Doe";

        // Assert
        comment.Author.Should().Be("Jane Doe");
    }

    [Fact]
    public void Message_WithValidValue_ShouldSetProperty()
    {
        // Arrange
        var comment = new TaskComment();

        // Act
        comment.Message = "Valid message";

        // Assert
        comment.Message.Should().Be("Valid message");
    }
}

