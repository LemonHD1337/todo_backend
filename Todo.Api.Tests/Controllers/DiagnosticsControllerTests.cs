using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using Todo.Api.Controllers;
using Todo.Api.Realtime;
using Todo.Api.Services;
using Xunit;

namespace Todo.Api.Tests.Controllers;

public class DiagnosticsControllerTests
{
    private readonly Mock<IHubContext<TasksHub>> _hubContextMock;
    private readonly Mock<ILogger<DiagnosticsController>> _loggerMock;
    private readonly DiagnosticsController _controller;

    public DiagnosticsControllerTests()
    {
        _hubContextMock = new Mock<IHubContext<TasksHub>>();
        _loggerMock = new Mock<ILogger<DiagnosticsController>>();
        
        var clientsMock = new Mock<IHubClients>();
        var clientProxyMock = new Mock<IClientProxy>();
        clientsMock.Setup(c => c.All).Returns(clientProxyMock.Object);
        _hubContextMock.Setup(h => h.Clients).Returns(clientsMock.Object);

        _controller = new DiagnosticsController(_hubContextMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void GetHealth_ShouldReturnHealthStatus()
    {
        // Act
        var result = _controller.GetHealth();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var message = okResult.Value.Should().BeOfType<string>().Subject;
        message.Should().Contain("Todo.Api is running");
        message.Should().Contain(DiagnosticsService.Version);
    }

    [Fact]
    public void RunSelfTest_ShouldReturnTestResults()
    {
        // Act
        var result = _controller.RunSelfTest();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var testResult = okResult.Value.Should().BeOfType<string>().Subject;
        testResult.Should().Contain("DIAGNOSTICS SELF-TEST");
        testResult.Should().Contain("ALL TESTS PASSED");
    }

    [Fact]
    public async Task BroadcastSample_ShouldSendSignalRMessage()
    {
        // Act
        var result = await _controller.BroadcastSample();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().NotBeNull();
        
        var clientsMock = Mock.Get(_hubContextMock.Object.Clients);
        clientsMock.Verify(c => c.All, Times.Once);
    }

    [Fact]
    public async Task BroadcastSample_ShouldReturnCorrectMessage()
    {
        // Act
        var result = await _controller.BroadcastSample();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value;
        response.Should().NotBeNull();
        
        var statusProperty = response!.GetType().GetProperty("status");
        statusProperty.Should().NotBeNull();
        statusProperty!.GetValue(response).Should().Be("Broadcast sent");
    }
}

