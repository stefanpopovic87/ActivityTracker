using ActivityTracker.Application.Abstractions.CQRS;
using ActivityTracker.Application.Models;
using ActivityTracker.Domain.Entities;

namespace ActivityTracker.Application.Activities.Queries.GetAll;

public sealed record GetActivitiesQuery(
	Guid? WorkflowId,
	Guid? AssigneeId,
	ActivityState? State
) : IQuery<IReadOnlyList<ActivityReadModel>>;
