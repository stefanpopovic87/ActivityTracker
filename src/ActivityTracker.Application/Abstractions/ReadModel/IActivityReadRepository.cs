using ActivityTracker.Application.Models;

namespace ActivityTracker.Application.Abstractions.ReadModel;

public interface IActivityReadRepository
{
	Task<ActivityReadModel?> GetAsync(Guid id, CancellationToken ct = default);
	Task<IReadOnlyList<ActivityReadModel>> QueryAsync(ActivityQueryFilter filter, CancellationToken ct = default);
}
