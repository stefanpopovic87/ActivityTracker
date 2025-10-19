using ActivityTracker.Application.Abstractions.CQRS;
using ActivityTracker.Application.Models;

namespace ActivityTracker.Application.Activities.Queries.Get;

public sealed record GetActivityQuery(Guid Id) : IQuery<ActivityReadModel?>;
