using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Data.Entities;
using TaskManager.Api.Features.Tasks.CreateTask;

namespace TaskManager.Api.Tests.Features.Tasks;

public sealed class CreateTaskHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly CreateTaskHandler _handler;

    public CreateTaskHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _handler = new CreateTaskHandler(_db);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesTaskAndReturnsResponse()
    {
        // Arrange
        var category = new Category
        {
            Id = Guid.CreateVersion7(),
            Name = "Work",
            Color = "#FF5733",
            CreatedAt = DateTimeOffset.UtcNow
        };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var command = new CreateTaskCommand(
            Title: "Write unit tests",
            Description: "Write tests for CreateTask handler",
            Priority: TaskPriority.High,
            DueDate: DateTimeOffset.UtcNow.AddDays(7),
            CategoryId: category.Id);

        // Act
        var result = await _handler.Handle(command, TestContext.Current.CancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Title.Should().Be("Write unit tests");
        result.Description.Should().Be("Write tests for CreateTask handler");
        result.Priority.Should().Be("High");
        result.Status.Should().Be("Pending");
        result.CategoryId.Should().Be(category.Id);

        var taskInDb = await _db.Tasks.FindAsync([result.Id], TestContext.Current.CancellationToken);
        taskInDb.Should().NotBeNull();
        taskInDb!.Title.Should().Be("Write unit tests");
    }

    [Fact]
    public async Task Handle_ValidCommand_SetsCreatedAtToUtcNow()
    {
        // Arrange
        var category = new Category
        {
            Id = Guid.CreateVersion7(),
            Name = "Personal",
            Color = "#00FF00",
            CreatedAt = DateTimeOffset.UtcNow
        };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var before = DateTimeOffset.UtcNow;

        var command = new CreateTaskCommand(
            Title: "Test task",
            Description: null,
            Priority: TaskPriority.Low,
            DueDate: null,
            CategoryId: category.Id);

        // Act
        var result = await _handler.Handle(command, TestContext.Current.CancellationToken);

        // Assert
        var after = DateTimeOffset.UtcNow;
        result.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    public void Dispose() => _db.Dispose();
}
