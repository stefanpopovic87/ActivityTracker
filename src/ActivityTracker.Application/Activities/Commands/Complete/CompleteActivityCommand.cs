using ActivityTracker.Application.Abstractions.CQRS;
using MediatR;

namespace ActivityTracker.Application.Activities.Commands.Complete;

public sealed record CompleteActivityCommand(Guid Id) : ICommand<Unit>;
