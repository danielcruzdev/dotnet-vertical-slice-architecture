using MediatR;
using TaskManager.Api.Data;
using TaskManager.Api.Data.Entities;

namespace TaskManager.Api.Features.Categories.CreateCategory;

public sealed class CreateCategoryHandler(AppDbContext db)
    : IRequestHandler<CreateCategoryCommand, CreateCategoryResponse>
{
    public async Task<CreateCategoryResponse> Handle(
        CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Id = Guid.CreateVersion7(),
            Name = request.Name,
            Color = request.Color,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);

        return new CreateCategoryResponse(
            category.Id,
            category.Name,
            category.Color,
            category.CreatedAt);
    }
}
