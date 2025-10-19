using ActivityTracker.Application.Abstractions.CQRS;
using ActivityTracker.Application.Abstractions.EventSourcing;
using ActivityTracker.Application.Abstractions.ReadModel;
using ActivityTracker.Domain.Entities;
using MediatR;

namespace ActivityTracker.Application.Activities.Commands.Cancel;

public sealed class CancelActivityCommandHandler
	: ICommandHandler<CancelActivityCommand, Unit>
{
	private readonly IEventStore _store;
	private readonly IActivityProjection _projection;

	public CancelActivityCommandHandler(IEventStore store, IActivityProjection projection)
	{
		_store = store;
		_projection = projection;
	}

	public async Task<Unit> Handle(CancelActivityCommand command, CancellationToken ct)
	{
		var history = await _store.LoadAsync(command.Id, ct);
		if (history.Count == 0)
			throw new KeyNotFoundException($"Activity '{command.Id}' not found.");

		var agg = Activity.FromHistory(history);
		var expectedVersion = agg.Version;

		agg.Cancel();

		var newEvents = agg.UncommittedEvents.ToArray();
		await _store.AppendAsync(command.Id, expectedVersion, newEvents, ct);
		foreach (var e in newEvents)
			await _projection.ApplyAsync(e, ct);

		agg.ClearUncommitted();
		return Unit.Value;
	}
}
