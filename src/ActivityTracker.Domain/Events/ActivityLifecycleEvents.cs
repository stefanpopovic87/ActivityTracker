namespace ActivityTracker.Domain.Events;

public sealed record ActivityCreated(
	Guid ActivityId,
	Guid WorkflowId,
	string Name,
	string? Description
) : DomainEvent(ActivityId);

public sealed record ActivityStarted(Guid ActivityId) : DomainEvent(ActivityId);

public sealed record ActivityCompleted(Guid ActivityId) : DomainEvent(ActivityId);

public sealed record ActivityCancelled(Guid ActivityId) : DomainEvent(ActivityId);
