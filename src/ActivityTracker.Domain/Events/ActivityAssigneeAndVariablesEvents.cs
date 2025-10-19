using System.Text.Json;

namespace ActivityTracker.Domain.Events;

public sealed record AssigneeSet(Guid ActivityId, Guid AssigneeId) : DomainEvent(ActivityId);

public sealed record AssigneeRemoved(Guid ActivityId) : DomainEvent(ActivityId);

public sealed record VariableAdded(Guid ActivityId, string Key, JsonElement Value) : DomainEvent(ActivityId);

public sealed record VariableChanged(Guid ActivityId, string Key, JsonElement Value) : DomainEvent(ActivityId);

public sealed record VariableRemoved(Guid ActivityId, string Key) : DomainEvent(ActivityId);
