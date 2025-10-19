using ActivityTracker.Application.Abstractions.CQRS;
using ActivityTracker.Application.Abstractions.ReadModel;
using ActivityTracker.Application.Models;

namespace ActivityTracker.Application.Activities.Queries.GetAll;

public sealed class GetActivitiesQueryHandler
  : IQueryHandler<GetActivitiesQuery, IReadOnlyList<ActivityReadModel>>
{
	private readonly IActivityReadRepository _repo;
	public GetActivitiesQueryHandler(IActivityReadRepository repo) => _repo = repo;

	public Task<IReadOnlyList<ActivityReadModel>> Handle(GetActivitiesQuery query, CancellationToken ct)
		=> _repo.QueryAsync(new ActivityQueryFilter(query.WorkflowId, query.AssigneeId, query.State), ct);
}
