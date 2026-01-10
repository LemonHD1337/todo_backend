using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Moq;
using Todo.Api.Controllers;
using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Interfaces;
using Todo.Api.Realtime;
using Xunit;

namespace Todo.Api.Tests.Controllers;

public class CategoriesControllerTests
{
    private readonly Mock<IRepository<Category>> _repositoryMock;
    private readonly Mock<IHubContext<TasksHub>> _hubContextMock;
    private readonly Mock<ILogger<CategoriesController>> _loggerMock;
    private readonly CategoriesController _controller;

    public CategoriesControllerTests()
    {
        _repositoryMock = new Mock<IRepository<Category>>();
        _hubContextMock = new Mock<IHubContext<TasksHub>>();
        _loggerMock = new Mock<ILogger<CategoriesController>>();
        
        var clientsMock = new Mock<IHubClients>();
        var clientProxyMock = new Mock<IClientProxy>();
        clientsMock.Setup(c => c.All).Returns(clientProxyMock.Object);
        _hubContextMock.Setup(h => h.Clients).Returns(clientsMock.Object);

        _controller = new CategoriesController(_repositoryMock.Object, _hubContextMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetCategories_ShouldReturnAllCategories()
    {
        // Arrange
        var categories = new List<Category>
        {
            new Category("Work", "#FF0000"),
            new Category("Home", "#00FF00")
        };
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(categories);

        // Act
        var result = await _controller.GetCategories();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedCategories = okResult.Value as IEnumerable<object>;
        returnedCategories.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateCategory_WithValidData_ShouldReturnCreatedCategory()
    {
        // Arrange
        var dto = new CreateCategoryDto("New Category", "#0000FF");
        Category? capturedCategory = null;
        
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Callback<Category>(c => capturedCategory = c)
            .ReturnsAsync((Category c) => c);

        // Act
        var result = await _controller.CreateCategory(dto);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(CategoriesController.GetCategories));
        
        capturedCategory.Should().NotBeNull();
        capturedCategory!.Name.Should().Be("New Category");
        capturedCategory.Color.Should().Be("#0000FF");
    }

    [Fact]
    public async Task CreateCategory_WithNullColor_ShouldUseDefaultColor()
    {
        // Arrange
        var dto = new CreateCategoryDto("Test", null);
        Category? capturedCategory = null;
        
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Callback<Category>(c => capturedCategory = c)
            .ReturnsAsync((Category c) => c);

        // Act
        await _controller.CreateCategory(dto);

        // Assert
        capturedCategory.Should().NotBeNull();
        capturedCategory!.Color.Should().Be("#808080");
    }

    [Fact]
    public async Task CreateCategory_ShouldSendSignalREvent()
    {
        // Arrange
        var dto = new CreateCategoryDto("Test", "#000000");
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => c);

        // Act
        await _controller.CreateCategory(dto);

        // Assert
        var clientsMock = Mock.Get(_hubContextMock.Object.Clients);
        clientsMock.Verify(c => c.All, Times.Once);
    }

    [Fact]
    public async Task DeleteCategory_WithExistingId_ShouldReturnNoContent()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        _repositoryMock.Setup(r => r.RemoveAsync(categoryId)).Returns(Task.CompletedTask);

        // Act
        var result = await _controller.DeleteCategory(categoryId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        _repositoryMock.Verify(r => r.RemoveAsync(categoryId), Times.Once);
    }

    [Fact]
    public async Task DeleteCategory_ShouldSendSignalREvent()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        _repositoryMock.Setup(r => r.RemoveAsync(categoryId)).Returns(Task.CompletedTask);

        // Act
        await _controller.DeleteCategory(categoryId);

        // Assert
        var clientsMock = Mock.Get(_hubContextMock.Object.Clients);
        clientsMock.Verify(c => c.All, Times.Once);
    }
}

