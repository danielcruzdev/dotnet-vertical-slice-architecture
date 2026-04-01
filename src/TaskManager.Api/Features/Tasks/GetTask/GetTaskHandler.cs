using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Common.Exceptions;
using TaskManager.Api.Data;

namespace TaskManager.Api.Features.Tasks.GetTask;

public sealed class GetTaskHandler(AppDbContext db) : IRequestHandler<GetTaskQuery, GetTaskResponse>
{
    public async Task<GetTaskResponse> Handle(GetTaskQuery request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Data.Entities.TaskItem), request.Id);

        return new GetTaskResponse(
            task.Id,
            task.Title,
            task.Description,
            task.Priority.ToString(),
            task.Status.ToString(),
            task.DueDate,
            task.CategoryId,
            task.Category.Name,
            task.CreatedAt,
            task.UpdatedAt);
    }
}
