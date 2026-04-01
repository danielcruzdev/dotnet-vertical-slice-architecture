using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Common.Exceptions;
using TaskManager.Api.Data;
using TaskManager.Api.Data.Entities;

namespace TaskManager.Api.Features.Tasks.CompleteTask;

public sealed class CompleteTaskHandler(AppDbContext db) : IRequestHandler<CompleteTaskCommand, CompleteTaskResponse>
{
    public async Task<CompleteTaskResponse> Handle(CompleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), request.Id);

        task.Status = TaskItemStatus.Completed;
        task.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return new CompleteTaskResponse(
            task.Id,
            task.Title,
            task.Status.ToString(),
            task.UpdatedAt);
    }
}
