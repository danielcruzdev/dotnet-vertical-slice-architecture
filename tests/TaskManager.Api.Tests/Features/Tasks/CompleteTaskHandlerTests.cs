using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Common.Exceptions;
using TaskManager.Api.Data;
using TaskManager.Api.Data.Entities;
using TaskManager.Api.Features.Tasks.CompleteTask;

namespace TaskManager.Api.Tests.Features.Tasks;

public sealed class CompleteTaskHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly CompleteTaskHandler _handler;

    public CompleteTaskHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _handler = new CompleteTaskHandler(_db);
    }

    [Fact]
    public async Task Handle_PendingTask_SetsStatusToCompleted()
    {
        // Arrange
        var category = new Category
        {
            Id = Guid.CreateVersion7(),
            Name = "Testing",
            Color = "#FFFF00",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var task = new TaskItem
        {
            Id = Guid.CreateVersion7(),
            Title = "Task to complete",
            Priority = TaskPriority.Medium,
            Status = TaskItemStatus.Pending,
            CategoryId = category.Id,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Categories.Add(category);
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var before = DateTimeOffset.UtcNow;

        // Act
        var result = await _handler.Handle(new CompleteTaskCommand(task.Id), TestContext.Current.CancellationToken);

        // Assert
        result.Status.Should().Be("Completed");
        result.UpdatedAt.Should().NotBeNull();
        result.UpdatedAt!.Value.Should().BeOnOrAfter(before);

        var updatedTask = await _db.Tasks.FindAsync([task.Id], TestContext.Current.CancellationToken);
        updatedTask!.Status.Should().Be(TaskItemStatus.Completed);
    }

    [Fact]
    public async Task Handle_NonExistingTask_ThrowsNotFoundException()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var act = () => _handler.Handle(new CompleteTaskCommand(nonExistentId), TestContext.Current.CancellationToken);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    public void Dispose() => _db.Dispose();
}
