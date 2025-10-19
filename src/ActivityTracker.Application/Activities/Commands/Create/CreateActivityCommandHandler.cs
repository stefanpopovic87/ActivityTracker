using ActivityTracker.Application.Abstractions.CQRS;
using ActivityTracker.Application.Abstractions.EventSourcing;
using ActivityTracker.Application.Abstractions.ReadModel;
using ActivityTracker.Domain.Entities;

namespace ActivityTracker.Application.Activities.Commands.Create;

public sealed class CreateActivityCommandHandler
	: ICommandHandler<CreateActivityCommand, Guid>
{
	private readonly IEventStore _store;
	private readonly IActivityProjection _projection;

	public CreateActivityCommandHandler(IEventStore store, IActivityProjection projection)
	{
		_store = store;
		_projection = projection;
	}

	public async Task<Guid> Handle(CreateActivityCommand command, CancellationToken ct)
	{
		var agg = Activity.Create(command.Id, command.WorkflowId, command.Name, command.Description);

		var newEvents = agg.UncommittedEvents.ToArray();
		await _store.AppendAsync(command.Id, expectedVersion: 0, newEvents, ct);

		foreach (var e in newEvents)
			await _projection.ApplyAsync(e, ct);

		agg.ClearUncommitted();
		return command.Id;
	}
}
