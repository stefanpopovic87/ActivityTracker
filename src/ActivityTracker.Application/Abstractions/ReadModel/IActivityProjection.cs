using ActivityTracker.Domain.Events;

namespace ActivityTracker.Application.Abstractions.ReadModel;

public interface IActivityProjection
{
	Task ApplyAsync(DomainEvent e, CancellationToken ct = default);
}
