using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;

namespace TaskManager.Api.Features.Categories.GetAllCategories;

public sealed class GetAllCategoriesHandler(AppDbContext db)
    : IRequestHandler<GetAllCategoriesQuery, IReadOnlyList<CategoryResponse>>
{
    public async Task<IReadOnlyList<CategoryResponse>> Handle(
        GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(
                c.Id,
                c.Name,
                c.Color,
                c.Tasks.Count,
                c.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
