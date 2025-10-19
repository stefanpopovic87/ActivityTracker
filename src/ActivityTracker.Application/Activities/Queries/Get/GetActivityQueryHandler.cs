using ActivityTracker.Application.Abstractions.CQRS;
using ActivityTracker.Application.Abstractions.ReadModel;
using ActivityTracker.Application.Models;

namespace ActivityTracker.Application.Activities.Queries.Get;

public sealed class GetActivityQueryHandler
	: IQueryHandler<GetActivityQuery, ActivityReadModel?>
{
	private readonly IActivityReadRepository _repo;

	public GetActivityQueryHandler(IActivityReadRepository repo) => _repo = repo;

	public Task<ActivityReadModel?> Handle(GetActivityQuery request, CancellationToken ct)
		=> _repo.GetAsync(request.Id, ct);
}