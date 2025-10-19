using ActivityTracker.Application.Abstractions.CQRS;
using MediatR;

namespace ActivityTracker.Application.Activities.Commands.Start;

public sealed record StartActivityCommand(Guid Id) : ICommand<Unit>;
