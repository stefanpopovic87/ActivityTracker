namespace ActivityTracker.Domain.Events;

public abstract record DomainEvent(Guid ActivityId)
{
	public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
	public int Version { get; set; }
}
