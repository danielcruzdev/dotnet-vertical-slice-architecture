using Carter;
using MediatR;

namespace TaskManager.Api.Features.Tasks.DeleteTask;

public sealed class DeleteTaskEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/tasks/{id:guid}", async (Guid id, ISender sender) =>
        {
            await sender.Send(new DeleteTaskCommand(id));
            return Results.NoContent();
        })
        .WithName("DeleteTask")
        .WithTags("Tasks")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithOpenApi();
    }
}
