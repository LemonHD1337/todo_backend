using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Enums;
using Todo.Api.Infrastructure;
using Todo.Api.Infrastructure.Repositories;
using Xunit;

namespace Todo.Api.Tests.Infrastructure.Repositories;

public class EfRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly EfRepository<Category> _categoryRepository;
    private readonly EfRepository<TodoTask> _taskRepository;

    public EfRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _categoryRepository = new EfRepository<Category>(_context);
        _taskRepository = new EfRepository<TodoTask>(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddEntityToDatabase()
    {
        // Arrange
        var category = new Category("Test Category", "#FF0000");

        // Act
        var result = await _categoryRepository.AddAsync(category);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(category.Id);
        
        var fromDb = await _context.Categories.FindAsync(category.Id);
        fromDb.Should().NotBeNull();
        fromDb!.Name.Should().Be("Test Category");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllEntities()
    {
        // Arrange
        var category1 = new Category("Category 1", "#FF0000");
        var category2 = new Category("Category 2", "#00FF00");
        await _categoryRepository.AddAsync(category1);
        await _categoryRepository.AddAsync(category2);

        // Act
        var result = await _categoryRepository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(c => c.Name == "Category 1");
        result.Should().Contain(c => c.Name == "Category 2");
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnEntity()
    {
        // Arrange
        var category = new Category("Test", "#000000");
        await _categoryRepository.AddAsync(category);

        // Act
        var result = await _categoryRepository.GetByIdAsync(category.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Test");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        var result = await _categoryRepository.GetByIdAsync(nonExistingId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateEntity()
    {
        // Arrange
        var category = new Category("Original", "#000000");
        await _categoryRepository.AddAsync(category);
        
        var originalUpdatedAt = category.UpdatedAt;
        Thread.Sleep(10);
        
        category.Name = "Updated";

        // Act
        var result = await _categoryRepository.UpdateAsync(category);

        // Assert
        result.Name.Should().Be("Updated");
        result.UpdatedAt.Should().BeAfter(originalUpdatedAt);
        
        var fromDb = await _context.Categories.FindAsync(category.Id);
        fromDb!.Name.Should().Be("Updated");
    }

    [Fact]
    public async Task RemoveAsync_WithExistingId_ShouldRemoveEntity()
    {
        // Arrange
        var category = new Category("To Delete", "#000000");
        await _categoryRepository.AddAsync(category);

        // Act
        await _categoryRepository.RemoveAsync(category.Id);

        // Assert
        var fromDb = await _context.Categories.FindAsync(category.Id);
        fromDb.Should().BeNull();
    }

    [Fact]
    public async Task RemoveAsync_WithNonExistingId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        Func<Task> act = async () => await _categoryRepository.RemoveAsync(nonExistingId);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{nonExistingId}*");
    }

    [Fact]
    public async Task Repository_ShouldWorkWithTodoTask()
    {
        // Arrange
        var category = new Category("Work", "#FF0000");
        await _categoryRepository.AddAsync(category);
        
        var task = new TodoTask("Test Task", "Description", category.Id, Priority.High);

        // Act
        await _taskRepository.AddAsync(task);
        var result = await _taskRepository.GetByIdAsync(task.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Title.Should().Be("Test Task");
        result.CategoryId.Should().Be(category.Id);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}

