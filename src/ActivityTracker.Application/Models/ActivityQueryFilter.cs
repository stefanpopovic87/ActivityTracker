using ActivityTracker.Domain.Entities;

namespace ActivityTracker.Application.Models;

public sealed record ActivityQueryFilter(Guid? WorkflowId, Guid? AssigneeId, ActivityState? State);
