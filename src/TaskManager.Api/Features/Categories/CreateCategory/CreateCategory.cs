using MediatR;

namespace TaskManager.Api.Features.Categories.CreateCategory;

public sealed record CreateCategoryCommand(
    string Name,
    string Color) : IRequest<CreateCategoryResponse>;

public sealed record CreateCategoryResponse(
    Guid Id,
    string Name,
    string Color,
    DateTimeOffset CreatedAt);
