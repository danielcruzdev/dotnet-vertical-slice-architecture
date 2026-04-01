using Carter;
using MediatR;

namespace TaskManager.Api.Features.Tasks.CompleteTask;

public sealed class CompleteTaskEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/api/tasks/{id:guid}/complete", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new CompleteTaskCommand(id));
            return Results.Ok(result);
        })
        .WithName("CompleteTask")
        .WithTags("Tasks")
        .Produces<CompleteTaskResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithOpenApi();
    }
}
