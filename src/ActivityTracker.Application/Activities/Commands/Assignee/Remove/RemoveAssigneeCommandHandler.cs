using ActivityTracker.Application.Abstractions.CQRS;
using ActivityTracker.Application.Abstractions.EventSourcing;
using ActivityTracker.Application.Abstractions.ReadModel;
using ActivityTracker.Domain.Entities;
using MediatR;

namespace ActivityTracker.Application.Activities.Commands.Assignee.Remove;

public sealed class RemoveAssigneeCommandHandler
	: ICommandHandler<RemoveAssigneeCommand, Unit>
{
	private readonly IEventStore _store;
	private readonly IActivityProjection _projection;

	public RemoveAssigneeCommandHandler(IEventStore store, IActivityProjection projection)
	{
		_store = store;
		_projection = projection;
	}

	public async Task<Unit> Handle(RemoveAssigneeCommand command, CancellationToken ct)
	{
		var history = await _store.LoadAsync(command.Id, ct);
		if (history.Count == 0)
			throw new KeyNotFoundException($"Activity '{command.Id}' not found.");

		var agg = Activity.FromHistory(history);
		var expectedVersion = agg.Version;

		agg.RemoveAssignee();

		var newEvents = agg.UncommittedEvents.ToArray();
		await _store.AppendAsync(command.Id, expectedVersion, newEvents, ct);
		foreach (var e in newEvents) await _projection.ApplyAsync(e, ct);

		agg.ClearUncommitted();
		return Unit.Value;
	}
}
