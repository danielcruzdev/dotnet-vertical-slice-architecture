using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Common.Exceptions;
using TaskManager.Api.Data;

namespace TaskManager.Api.Features.Tasks.DeleteTask;

public sealed class DeleteTaskHandler(AppDbContext db) : IRequestHandler<DeleteTaskCommand>
{
    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Data.Entities.TaskItem), request.Id);

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(cancellationToken);
    }
}
