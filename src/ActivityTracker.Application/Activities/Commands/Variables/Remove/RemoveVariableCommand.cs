using ActivityTracker.Application.Abstractions.CQRS;
using MediatR;

namespace ActivityTracker.Application.Activities.Commands.Variables.Remove;

public sealed record RemoveVariableCommand(
	Guid Id,
	string Key
) : ICommand<Unit>;
