using ActivityTracker.Application.Abstractions.CQRS;
using MediatR;
using System.Text.Json;

namespace ActivityTracker.Application.Activities.Commands.Variables.Add;

public sealed record AddVariableCommand(
	Guid Id,
	string Key,
	JsonElement Value
) : ICommand<Unit>;
