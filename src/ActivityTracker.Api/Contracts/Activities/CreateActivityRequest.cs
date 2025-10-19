public sealed record CreateActivityRequest(
	Guid WorkflowId,
	string Name,
	string? Description
);
