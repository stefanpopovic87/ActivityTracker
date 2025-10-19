using ActivityTracker.Application.Abstractions.EventSourcing;
using ActivityTracker.Domain.Events;

namespace ActivityTracker.Infrastructure.EventStore;

public sealed class InMemoryEventStore : IEventStore
{
	private readonly Dictionary<Guid, List<DomainEvent>> _streams = [];
	private readonly object _lock = new();

	public Task<IReadOnlyList<DomainEvent>> LoadAsync(Guid aggregateId, CancellationToken ct = default)
	{
		lock (_lock)
		{
			if (_streams.TryGetValue(aggregateId, out var list))
				return Task.FromResult((IReadOnlyList<DomainEvent>)[.. list]);

			return Task.FromResult((IReadOnlyList<DomainEvent>)[]);
		}
	}

	public Task AppendAsync(Guid aggregateId, int expectedVersion, IEnumerable<DomainEvent> newEvents, CancellationToken ct = default)
	{
		lock (_lock)
		{
			if (!_streams.TryGetValue(aggregateId, out var list))
			{
				if (expectedVersion != 0)
					throw new InvalidOperationException($"Stream {aggregateId} not found. ExpectedVersion={expectedVersion}.");
				list = new List<DomainEvent>();
				_streams[aggregateId] = list;
			}
			else
			{
				var currentVersion = list.Count;
				if (currentVersion != expectedVersion)
					throw new InvalidOperationException(
						$"Concurrency conflict for {aggregateId}. Expected v{expectedVersion}, actual v{currentVersion}.");
			}

			var next = list.Count + 1;
			foreach (var e in newEvents)
			{
				e.Version = next++;
				list.Add(e);
			}
		}

		return Task.CompletedTask;
	}
}
