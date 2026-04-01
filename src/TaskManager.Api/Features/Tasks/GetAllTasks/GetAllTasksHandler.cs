using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;

namespace TaskManager.Api.Features.Tasks.GetAllTasks;

public sealed class GetAllTasksHandler(AppDbContext db) : IRequestHandler<GetAllTasksQuery, GetAllTasksResponse>
{
    public async Task<GetAllTasksResponse> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var query = db.Tasks
            .Include(t => t.Category)
            .AsQueryable();

        if (request.Status.HasValue)
            query = query.Where(t => t.Status == request.Status.Value);

        if (request.Priority.HasValue)
            query = query.Where(t => t.Priority == request.Priority.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new TaskSummaryResponse(
                t.Id,
                t.Title,
                t.Priority.ToString(),
                t.Status.ToString(),
                t.DueDate,
                t.Category.Name,
                t.CreatedAt))
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        return new GetAllTasksResponse(items, totalCount, request.Page, request.PageSize, totalPages);
    }
}
