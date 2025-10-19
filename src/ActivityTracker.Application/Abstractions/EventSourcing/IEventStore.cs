using ActivityTracker.Domain.Events;

namespace ActivityTracker.Application.Abstractions.EventSourcing;

public interface IEventStore
{
	Task<IReadOnlyList<DomainEvent>> LoadAsync(Guid aggregateId, CancellationToken ct = default);

	Task AppendAsync(Guid aggregateId, int expectedVersion, IEnumerable<DomainEvent> newEvents, CancellationToken ct = default);
}
