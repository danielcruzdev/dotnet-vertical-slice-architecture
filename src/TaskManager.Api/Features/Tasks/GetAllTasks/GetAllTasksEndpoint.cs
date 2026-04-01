using Carter;
using MediatR;
using TaskManager.Api.Data.Entities;

namespace TaskManager.Api.Features.Tasks.GetAllTasks;

public sealed class GetAllTasksEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/tasks", async (
            TaskItemStatus? status,
            TaskPriority? priority,
            int? page,
            int? pageSize,
            ISender sender) =>
        {
            var query = new GetAllTasksQuery(
                status,
                priority,
                page ?? 1,
                pageSize ?? 10);

            var result = await sender.Send(query);
            return Results.Ok(result);
        })
        .WithName("GetAllTasks")
        .WithTags("Tasks")
        .Produces<GetAllTasksResponse>()
        .WithOpenApi();
    }
}
