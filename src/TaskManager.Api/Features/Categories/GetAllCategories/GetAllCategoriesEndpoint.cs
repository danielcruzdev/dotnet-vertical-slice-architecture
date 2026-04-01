using Carter;
using MediatR;

namespace TaskManager.Api.Features.Categories.GetAllCategories;

public sealed class GetAllCategoriesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/categories", async (ISender sender) =>
        {
            var result = await sender.Send(new GetAllCategoriesQuery());
            return Results.Ok(result);
        })
        .WithName("GetAllCategories")
        .WithTags("Categories")
        .Produces<IReadOnlyList<CategoryResponse>>()
        .WithOpenApi();
    }
}
