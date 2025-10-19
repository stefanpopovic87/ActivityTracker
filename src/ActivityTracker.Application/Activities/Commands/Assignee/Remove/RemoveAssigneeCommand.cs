using ActivityTracker.Application.Abstractions.CQRS;
using MediatR;

namespace ActivityTracker.Application.Activities.Commands.Assignee.Remove;

public sealed record RemoveAssigneeCommand(Guid Id) : ICommand<Unit>;
