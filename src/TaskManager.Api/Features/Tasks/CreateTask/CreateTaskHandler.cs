using MediatR;
using TaskManager.Api.Data;
using TaskManager.Api.Data.Entities;

namespace TaskManager.Api.Features.Tasks.CreateTask;

public sealed class CreateTaskHandler(AppDbContext db) : IRequestHandler<CreateTaskCommand, CreateTaskResponse>
{
    public async Task<CreateTaskResponse> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = new TaskItem
        {
            Id = Guid.CreateVersion7(),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = TaskItemStatus.Pending,
            DueDate = request.DueDate,
            CategoryId = request.CategoryId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);

        return new CreateTaskResponse(
            task.Id,
            task.Title,
            task.Description,
            task.Priority.ToString(),
            task.Status.ToString(),
            task.DueDate,
            task.CategoryId,
            task.CreatedAt);
    }
}
