using Carter;
using MediatR;

namespace TaskManager.Api.Features.Tasks.CreateTask;

public sealed class CreateTaskEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/tasks", async (CreateTaskCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return Results.Created($"/api/tasks/{result.Id}", result);
        })
        .WithName("CreateTask")
        .WithTags("Tasks")
        .Produces<CreateTaskResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .WithOpenApi();
    }
}
