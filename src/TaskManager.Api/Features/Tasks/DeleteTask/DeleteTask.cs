using MediatR;

namespace TaskManager.Api.Features.Tasks.DeleteTask;

public sealed record DeleteTaskCommand(Guid Id) : IRequest;
