using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Common.Exceptions;
using TaskManager.Api.Data;
using TaskManager.Api.Data.Entities;
using TaskManager.Api.Features.Tasks.GetTask;

namespace TaskManager.Api.Tests.Features.Tasks;

public sealed class GetTaskHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly GetTaskHandler _handler;

    public GetTaskHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _handler = new GetTaskHandler(_db);
    }

    [Fact]
    public async Task Handle_ExistingTask_ReturnsTaskWithCategory()
    {
        // Arrange
        var category = new Category
        {
            Id = Guid.CreateVersion7(),
            Name = "Development",
            Color = "#0000FF",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var task = new TaskItem
        {
            Id = Guid.CreateVersion7(),
            Title = "Implement feature",
            Description = "Build the thing",
            Priority = TaskPriority.High,
            Status = TaskItemStatus.InProgress,
            CategoryId = category.Id,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Categories.Add(category);
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Act
        var result = await _handler.Handle(new GetTaskQuery(task.Id), TestContext.Current.CancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(task.Id);
        result.Title.Should().Be("Implement feature");
        result.Priority.Should().Be("High");
        result.Status.Should().Be("InProgress");
        result.CategoryName.Should().Be("Development");
    }

    [Fact]
    public async Task Handle_NonExistingTask_ThrowsNotFoundException()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var act = () => _handler.Handle(new GetTaskQuery(nonExistentId), TestContext.Current.CancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"*'{nonExistentId}'*");
    }

    public void Dispose() => _db.Dispose();
}
