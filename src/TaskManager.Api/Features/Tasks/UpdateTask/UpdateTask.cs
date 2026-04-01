using MediatR;
using TaskManager.Api.Data.Entities;

namespace TaskManager.Api.Features.Tasks.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid Id,
    string Title,
    string? Description,
    TaskPriority Priority,
    TaskItemStatus Status,
    DateTimeOffset? DueDate,
    Guid CategoryId) : IRequest<UpdateTaskResponse>;

public sealed record UpdateTaskResponse(
    Guid Id,
    string Title,
    string? Description,
    string Priority,
    string Status,
    DateTimeOffset? DueDate,
    Guid CategoryId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
