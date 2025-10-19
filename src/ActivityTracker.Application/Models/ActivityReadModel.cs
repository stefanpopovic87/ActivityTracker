using ActivityTracker.Domain.Entities;
using System.Text.Json;

namespace ActivityTracker.Application.Models;

public sealed class ActivityReadModel
{
	public Guid Id { get; init; }
	public Guid WorkflowId { get; set; }
	public Guid? AssigneeId { get; set; }
	public string Name { get; set; } = default!;
	public string? Description { get; set; }
	public ActivityState State { get; set; }
	public Dictionary<string, JsonElement> Variables { get; set; } = new(StringComparer.OrdinalIgnoreCase);
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
}
