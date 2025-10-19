using ActivityTracker.Application.Abstractions.CQRS;
using MediatR;
using System.Text.Json;

namespace ActivityTracker.Application.Activities.Commands.Variables.Change;

public sealed record ChangeVariableCommand(
	Guid Id,
	string Key,
	JsonElement Value
) : ICommand<Unit>;
