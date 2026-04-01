using MediatR;

namespace TaskManager.Api.Features.Categories.GetAllCategories;

public sealed record GetAllCategoriesQuery : IRequest<IReadOnlyList<CategoryResponse>>;

public sealed record CategoryResponse(
    Guid Id,
    string Name,
    string Color,
    int TaskCount,
    DateTimeOffset CreatedAt);
