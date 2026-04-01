using Carter;
using MediatR;
using TaskManager.Api.Data.Entities;

namespace TaskManager.Api.Features.Tasks.UpdateTask;

public sealed class UpdateTaskEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/tasks/{id:guid}", async (Guid id, UpdateTaskRequest request, ISender sender) =>
        {
            var command = new UpdateTaskCommand(
                id,
                request.Title,
                request.Description,
                request.Priority,
                request.Status,
                request.DueDate,
                request.CategoryId);

            var result = await sender.Send(command);
            return Results.Ok(result);
        })
        .WithName("UpdateTask")
        .WithTags("Tasks")
        .Produces<UpdateTaskResponse>()
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithOpenApi();
    }
}

public sealed record UpdateTaskRequest(
    string Title,
    string? Description,
    TaskPriority Priority,
    TaskItemStatus Status,
    DateTimeOffset? DueDate,
    Guid CategoryId);
