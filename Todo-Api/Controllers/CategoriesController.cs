using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Interfaces;
using Todo.Api.Realtime;

namespace Todo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IRepository<Category> _repository;
    private readonly IHubContext<TasksHub> _hubContext;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(
        IRepository<Category> repository,
        IHubContext<TasksHub> hubContext,
        ILogger<CategoriesController> logger)
    {
        _repository = repository;
        _hubContext = hubContext;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetCategories()
    {
        var categories = await _repository.GetAllAsync();

        var result = categories.Select(c => new
        {
            c.Id,
            c.Name,
            c.Color,
            c.CreatedAt,
            c.UpdatedAt
        });

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<object>> CreateCategory([FromBody] CreateCategoryDto dto)
    {
        var category = new Category(dto.Name, dto.Color ?? "#808080");
        await _repository.AddAsync(category);

        var result = new
        {
            category.Id,
            category.Name,
            category.Color,
            category.CreatedAt,
            category.UpdatedAt
        };

        await _hubContext.Clients.All.SendAsync("CategoryCreated", result);
        _logger.LogInformation("Category created: {CategoryId}", category.Id);

        return CreatedAtAction(nameof(GetCategories), new { id = category.Id }, result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategory(Guid id)
    {
        await _repository.RemoveAsync(id);

        await _hubContext.Clients.All.SendAsync("CategoryDeleted", new { id });
        _logger.LogInformation("Category deleted: {CategoryId}", id);

        return NoContent();
    }
}

public record CreateCategoryDto(string Name, string? Color);

