using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Todo.Api.Realtime;
using Todo.Api.Services;

namespace Todo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiagnosticsController : ControllerBase
{
    private readonly IHubContext<TasksHub> _hubContext;
    private readonly ILogger<DiagnosticsController> _logger;

    public DiagnosticsController(
        IHubContext<TasksHub> hubContext,
        ILogger<DiagnosticsController> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    [HttpGet("health")]
    public ActionResult<string> GetHealth()
    {
        return Ok($"Todo.Api is running. Version: {DiagnosticsService.Version}");
    }

    [HttpGet("self-test")]
    public ActionResult<string> RunSelfTest()
    {
        var result = DiagnosticsService.RunSelfTest();
        _logger.LogInformation("Self-test executed");
        return Ok(result);
    }

    [HttpGet("broadcast-sample")]
    public async Task<ActionResult> BroadcastSample()
    {
        var message = new
        {
            Type = "Info",
            Message = "This is a sample broadcast from the diagnostics endpoint",
            Timestamp = DateTime.UtcNow
        };

        await _hubContext.Clients.All.SendAsync("Info", message);
        _logger.LogInformation("Sample broadcast sent");

        return Ok(new { status = "Broadcast sent", message });
    }
}

