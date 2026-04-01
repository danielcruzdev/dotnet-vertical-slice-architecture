using MediatR;
using TaskManager.Api.Data.Entities;

namespace TaskManager.Api.Features.Tasks.CreateTask;

public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    TaskPriority Priority,
    DateTimeOffset? DueDate,
    Guid CategoryId) : IRequest<CreateTaskResponse>;

public sealed record CreateTaskResponse(
    Guid Id,
    string Title,
    string? Description,
    string Priority,
    string Status,
    DateTimeOffset? DueDate,
    Guid CategoryId,
    DateTimeOffset CreatedAt);
