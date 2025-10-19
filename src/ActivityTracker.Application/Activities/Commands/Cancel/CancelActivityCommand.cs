using ActivityTracker.Application.Abstractions.CQRS;
using MediatR;

namespace ActivityTracker.Application.Activities.Commands.Cancel;

public sealed record CancelActivityCommand(Guid Id) : ICommand<Unit>;
