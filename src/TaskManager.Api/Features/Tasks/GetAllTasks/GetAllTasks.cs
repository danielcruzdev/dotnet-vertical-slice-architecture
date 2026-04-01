using MediatR;
using TaskManager.Api.Data.Entities;

namespace TaskManager.Api.Features.Tasks.GetAllTasks;

public sealed record GetAllTasksQuery(
    TaskItemStatus? Status,
    TaskPriority? Priority,
    int Page = 1,
    int PageSize = 10) : IRequest<GetAllTasksResponse>;

public sealed record TaskSummaryResponse(
    Guid Id,
    string Title,
    string Priority,
    string Status,
    DateTimeOffset? DueDate,
    string CategoryName,
    DateTimeOffset CreatedAt);

public sealed record GetAllTasksResponse(
    IReadOnlyList<TaskSummaryResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);
