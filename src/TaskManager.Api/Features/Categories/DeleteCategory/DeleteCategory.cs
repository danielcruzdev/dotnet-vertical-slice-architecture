using MediatR;

namespace TaskManager.Api.Features.Categories.DeleteCategory;

public sealed record DeleteCategoryCommand(Guid Id) : IRequest;
