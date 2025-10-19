using ActivityTracker.Domain.Events;
using System.Text.Json;

namespace ActivityTracker.Domain.Entities;

public class Activity
{
	public Guid Id { get; private set; }
	public Guid WorkflowId { get; private set; }
	public Guid? AssigneeId { get; private set; }
	public string Name { get; private set; } = default!;
	public string? Description { get; private set; }
	public ActivityState State { get; private set; } = ActivityState.Created;

	private readonly Dictionary<string, JsonElement> _variables = new(StringComparer.OrdinalIgnoreCase);
	public IReadOnlyDictionary<string, JsonElement> Variables => _variables;

	public int Version { get; private set; } = 0;

	private readonly List<DomainEvent> _uncommitted = [];
	public IReadOnlyCollection<DomainEvent> UncommittedEvents => _uncommitted.AsReadOnly();

	private Activity() { }

	public static Activity Create(Guid id, Guid workflowId, string name, string? description)
	{
		if (string.IsNullOrWhiteSpace(name))
			throw new ArgumentException("Name is required.", nameof(name));

		var agg = new Activity();
		agg.Apply(new ActivityCreated(id, workflowId, name, description));
		return agg;
	}

	public void Start()
	{
		EnsureMutable();
		if (State != ActivityState.Created)
			throw new InvalidOperationException("Can start only from Created.");
		Apply(new ActivityStarted(Id));
	}

	public void Complete()
	{
		EnsureMutable();
		if (State != ActivityState.InProgress)
			throw new InvalidOperationException("Can complete only from InProgress.");
		Apply(new ActivityCompleted(Id));
	}

	public void Cancel()
	{
		EnsureMutable();
		if (State is ActivityState.Completed or ActivityState.Cancelled)
			throw new InvalidOperationException("Already terminal.");
		Apply(new ActivityCancelled(Id));
	}

	public void SetAssignee(Guid assigneeId)
	{
		EnsureMutable();
		Apply(new AssigneeSet(Id, assigneeId));
	}

	public void RemoveAssignee()
	{
		EnsureMutable();
		if (AssigneeId is null) return;
		Apply(new AssigneeRemoved(Id));
	}

	public void AddVariable(string key, JsonElement value)
	{
		EnsureMutable();
		if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Key is required.", nameof(key));
		if (_variables.ContainsKey(key)) throw new InvalidOperationException($"Variable '{key}' already exists.");
		Apply(new VariableAdded(Id, key, value));
	}

	public void ChangeVariable(string key, JsonElement value)
	{
		EnsureMutable();
		if (!_variables.ContainsKey(key)) throw new KeyNotFoundException($"Variable '{key}' not found.");
		Apply(new VariableChanged(Id, key, value));
	}

	public void RemoveVariable(string key)
	{
		EnsureMutable();
		if (!_variables.ContainsKey(key)) return;
		Apply(new VariableRemoved(Id, key));
	}

	public void LoadFromHistory(IEnumerable<DomainEvent> events)
	{
		foreach (var @event in events)
			When(@event);

		Version = events.LastOrDefault()?.Version ?? 0;
	}

	public static Activity FromHistory(IEnumerable<DomainEvent> history)
	{
		var activity = new Activity();
		activity.LoadFromHistory(history);
		return activity;
	}

	private void Apply(DomainEvent @event)
	{
		When(@event);
		_uncommitted.Add(@event);
	}

	private void When(DomainEvent @event)
	{
		switch (@event)
		{
			case ActivityCreated x:
				Id = x.ActivityId;
				WorkflowId = x.WorkflowId;
				Name = x.Name;
				Description = x.Description;
				State = ActivityState.Created;
				break;

			case ActivityStarted:
				State = ActivityState.InProgress;
				break;

			case ActivityCompleted:
				State = ActivityState.Completed;
				break;

			case ActivityCancelled:
				State = ActivityState.Cancelled;
				break;

			case AssigneeSet x:
				AssigneeId = x.AssigneeId;
				break;

			case AssigneeRemoved:
				AssigneeId = null;
				break;

			case VariableAdded x:
				_variables[x.Key] = x.Value;
				break;

			case VariableChanged x:
				_variables[x.Key] = x.Value;
				break;

			case VariableRemoved x:
				_variables.Remove(x.Key);
				break;

			default:
				throw new InvalidOperationException(
					$"Event type '{@event.GetType().Name}' is not supported by Activity aggregate.");
		}
	}

	private void EnsureMutable()
	{
		if (State is ActivityState.Completed or ActivityState.Cancelled)
			throw new InvalidOperationException("Terminal state; no further changes allowed.");
	}

	public void ClearUncommitted() => _uncommitted.Clear();
}
