using Carter;
using MediatR;

namespace TaskManager.Api.Features.Tasks.GetTask;

public sealed class GetTaskEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/tasks/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetTaskQuery(id));
            return Results.Ok(result);
        })
        .WithName("GetTask")
        .WithTags("Tasks")
        .Produces<GetTaskResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithOpenApi();
    }
}
