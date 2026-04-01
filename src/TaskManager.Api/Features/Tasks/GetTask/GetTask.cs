using MediatR;

namespace TaskManager.Api.Features.Tasks.GetTask;

public sealed record GetTaskQuery(Guid Id) : IRequest<GetTaskResponse>;

public sealed record GetTaskResponse(
    Guid Id,
    string Title,
    string? Description,
    string Priority,
    string Status,
    DateTimeOffset? DueDate,
    Guid CategoryId,
    string CategoryName,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
