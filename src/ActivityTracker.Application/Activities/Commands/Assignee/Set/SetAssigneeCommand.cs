using ActivityTracker.Application.Abstractions.CQRS;
using MediatR;

namespace ActivityTracker.Application.Activities.Commands.Assignee.Set;

public sealed record SetAssigneeCommand(Guid Id, Guid AssigneeId) : ICommand<Unit>;
