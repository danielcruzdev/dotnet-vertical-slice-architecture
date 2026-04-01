using MediatR;

namespace TaskManager.Api.Features.Tasks.CompleteTask;

public sealed record CompleteTaskCommand(Guid Id) : IRequest<CompleteTaskResponse>;

public sealed record CompleteTaskResponse(
    Guid Id,
    string Title,
    string Status,
    DateTimeOffset? UpdatedAt);
