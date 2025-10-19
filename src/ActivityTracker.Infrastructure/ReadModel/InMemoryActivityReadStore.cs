using ActivityTracker.Application.Abstractions.ReadModel;
using ActivityTracker.Application.Models;
using ActivityTracker.Domain.Entities;
using ActivityTracker.Domain.Events;

namespace ActivityTracker.Infrastructure.ReadModel;

public sealed class InMemoryActivityReadStore
	: IActivityProjection, IActivityReadRepository
{
	private readonly Dictionary<Guid, ActivityReadModel> _read = new();
	private readonly object _lock = new();

	// Projekcija: primeni event na read model (instant "brzo čitanje")
	public Task ApplyAsync(DomainEvent e, CancellationToken ct = default)
	{
		lock (_lock)
		{
			switch (e)
			{
				case ActivityCreated x:
					_read[x.ActivityId] = new ActivityReadModel
					{
						Id = x.ActivityId,
						WorkflowId = x.WorkflowId,
						Name = x.Name,
						Description = x.Description,
						State = ActivityState.Created,
						CreatedAt = x.OccurredAt,
						UpdatedAt = x.OccurredAt
					};
					break;

				case ActivityStarted x:
					if (_read.TryGetValue(x.ActivityId, out var a1))
					{
						a1.State = ActivityState.InProgress;
						a1.UpdatedAt = x.OccurredAt;
					}
					break;

				case ActivityCompleted x:
					if (_read.TryGetValue(x.ActivityId, out var a2))
					{
						a2.State = ActivityState.Completed;
						a2.UpdatedAt = x.OccurredAt;
					}
					break;

				case ActivityCancelled x:
					if (_read.TryGetValue(x.ActivityId, out var a3))
					{
						a3.State = ActivityState.Cancelled;
						a3.UpdatedAt = x.OccurredAt;
					}
					break;

				case AssigneeSet x:
					if (_read.TryGetValue(x.ActivityId, out var a4))
					{
						a4.AssigneeId = x.AssigneeId;
						a4.UpdatedAt = x.OccurredAt;
					}
					break;

				case AssigneeRemoved x:
					if (_read.TryGetValue(x.ActivityId, out var a5))
					{
						a5.AssigneeId = null;
						a5.UpdatedAt = x.OccurredAt;
					}
					break;

				case VariableAdded x:
					if (_read.TryGetValue(x.ActivityId, out var a6))
					{
						a6.Variables[x.Key] = x.Value;
						a6.UpdatedAt = x.OccurredAt;
					}
					break;

				case VariableChanged x:
					if (_read.TryGetValue(x.ActivityId, out var a7))
					{
						a7.Variables[x.Key] = x.Value;
						a7.UpdatedAt = x.OccurredAt;
					}
					break;

				case VariableRemoved x:
					if (_read.TryGetValue(x.ActivityId, out var a8))
					{
						a8.Variables.Remove(x.Key);
						a8.UpdatedAt = x.OccurredAt;
					}
					break;

				default:
					throw new InvalidOperationException($"Unhandled event type {e.GetType().Name} in projection.");
			}
		}

		return Task.CompletedTask;
	}

	public Task<ActivityReadModel?> GetAsync(Guid id, CancellationToken ct = default)
	{
		lock (_lock)
		{
			_read.TryGetValue(id, out var model);
			return Task.FromResult(model);
		}
	}

	public Task<IReadOnlyList<ActivityReadModel>> QueryAsync(ActivityQueryFilter filter, CancellationToken ct = default)
	{
		lock (_lock)
		{
			IEnumerable<ActivityReadModel> q = _read.Values;

			if (filter.WorkflowId is Guid wf) q = q.Where(a => a.WorkflowId == wf);
			if (filter.AssigneeId is Guid asg) q = q.Where(a => a.AssigneeId == asg);
			if (filter.State is ActivityState st) q = q.Where(a => a.State == st);

			return Task.FromResult((IReadOnlyList<ActivityReadModel>)q.ToList());
		}
	}
}
