using FluentAssertions;
using Todo.Api.Services;
using Xunit;

namespace Todo.Api.Tests.Services;

public class DiagnosticsServiceTests
{
    [Fact]
    public void Version_ShouldBeSet()
    {
        // Assert
        DiagnosticsService.Version.Should().NotBeNullOrEmpty();
        DiagnosticsService.Version.Should().Be("1.0.0");
    }

    [Fact]
    public void RunSelfTest_ShouldReturnSuccessMessage()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain("DIAGNOSTICS SELF-TEST");
        result.Should().Contain("ALL TESTS PASSED");
    }

    [Fact]
    public void RunSelfTest_ShouldTestCategoryCreation()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().Contain("Category created");
        result.Should().Contain("✓");
    }

    [Fact]
    public void RunSelfTest_ShouldTestTodoTaskCreation()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().Contain("TodoTask created");
        result.Should().Contain("✓");
    }

    [Fact]
    public void RunSelfTest_ShouldTestMarkDone()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().Contain("MarkDone() test");
        result.Should().Contain("Todo -> Done");
        result.Should().Contain("✓");
    }

    [Fact]
    public void RunSelfTest_ShouldTestPriorityComparison()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().Contain("Priority comparison");
        result.Should().Contain("Low < High = True");
        result.Should().Contain("High > Low = True");
        result.Should().Contain("✓");
    }

    [Fact]
    public void RunSelfTest_ShouldTestPriorityAddition()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().Contain("Priority addition");
        result.Should().Contain("✓");
    }

    [Fact]
    public void RunSelfTest_ShouldTestPriorityOverflow()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().Contain("Priority overflow");
        result.Should().Contain("capped at 3");
        result.Should().Contain("✓");
    }

    [Fact]
    public void RunSelfTest_ShouldTestUpdateTimestamp()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().Contain("UpdateTimestamp() test");
        result.Should().Contain("Changed = True");
        result.Should().Contain("✓");
    }

    [Fact]
    public void RunSelfTest_ShouldTestValidation()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().Contain("Validation test");
        result.Should().Contain("Empty name correctly rejected");
        result.Should().Contain("✓");
    }

    [Fact]
    public void RunSelfTest_ShouldNotContainFailures()
    {
        // Act
        var result = DiagnosticsService.RunSelfTest();

        // Assert
        result.Should().NotContain("✗");
        result.Should().NotContain("FAILED");
    }
}

