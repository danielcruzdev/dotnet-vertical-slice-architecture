using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Common.Exceptions;
using TaskManager.Api.Data;

namespace TaskManager.Api.Features.Categories.DeleteCategory;

public sealed class DeleteCategoryHandler(AppDbContext db) : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await db.Categories
            .Include(c => c.Tasks)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Data.Entities.Category), request.Id);

        if (category.Tasks.Count != 0)
            throw new InvalidOperationException(
                $"Cannot delete category '{category.Name}' because it has {category.Tasks.Count} associated task(s). " +
                "Please reassign or delete the tasks first.");

        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
    }
}
