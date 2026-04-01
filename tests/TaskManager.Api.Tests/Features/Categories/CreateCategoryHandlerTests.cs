using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Features.Categories.CreateCategory;

namespace TaskManager.Api.Tests.Features.Categories;

public sealed class CreateCategoryHandlerTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly CreateCategoryHandler _handler;

    public CreateCategoryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _handler = new CreateCategoryHandler(_db);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesCategoryAndReturnsResponse()
    {
        // Arrange
        var command = new CreateCategoryCommand(
            Name: "Development",
            Color: "#FF5733");

        // Act
        var result = await _handler.Handle(command, TestContext.Current.CancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Name.Should().Be("Development");
        result.Color.Should().Be("#FF5733");

        var categoryInDb = await _db.Categories.FindAsync([result.Id], TestContext.Current.CancellationToken);
        categoryInDb.Should().NotBeNull();
        categoryInDb!.Name.Should().Be("Development");
    }

    [Fact]
    public async Task Handle_ValidCommand_SetsCreatedAtToUtcNow()
    {
        // Arrange
        var before = DateTimeOffset.UtcNow;

        var command = new CreateCategoryCommand(
            Name: "Design",
            Color: "#00FF00");

        // Act
        var result = await _handler.Handle(command, TestContext.Current.CancellationToken);

        // Assert
        var after = DateTimeOffset.UtcNow;
        result.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public async Task Handle_MultipleCalls_CreatesDistinctCategories()
    {
        // Arrange
        var command1 = new CreateCategoryCommand("Backend", "#111111");
        var command2 = new CreateCategoryCommand("Frontend", "#222222");

        // Act
        var result1 = await _handler.Handle(command1, TestContext.Current.CancellationToken);
        var result2 = await _handler.Handle(command2, TestContext.Current.CancellationToken);

        // Assert
        result1.Id.Should().NotBe(result2.Id);
        var count = await _db.Categories.CountAsync(TestContext.Current.CancellationToken);
        count.Should().Be(2);
    }

    public void Dispose() => _db.Dispose();
}
