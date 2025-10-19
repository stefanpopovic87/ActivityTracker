using ActivityTracker.Application.Abstractions.CQRS;

namespace ActivityTracker.Application.Activities.Commands.Create;

public sealed record CreateActivityCommand(
	Guid Id,
	Guid WorkflowId,
	string Name,
	string? Description
) : ICommand<Guid>;