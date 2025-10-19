using ActivityTracker.Domain.Entities;
using FluentAssertions;
using System.Text.Json;

namespace ActivityTracker.UnitTests.Domain;

public class ActivityTests
{
	[Fact]
	public void Create_sets_initial_state_and_emits_event()
	{
		var id = Guid.NewGuid();
		var wf = Guid.NewGuid();

		var agg = Activity.Create(id, wf, "Onboarding", "Create user");

		agg.State.Should().Be(ActivityState.Created);
		agg.UncommittedEvents.Should().NotBeEmpty();
	}

	[Fact]
	public void Start_from_created_transitions_to_inprogress()
	{
		var id = Guid.NewGuid();
		var wf = Guid.NewGuid();
		var a = Activity.Create(id, wf, "Onboarding", "Desc");
		a.ClearUncommitted();

		a.Start();

		a.State.Should().Be(ActivityState.InProgress);
		a.UncommittedEvents.Should().ContainSingle(e => e.GetType().Name == "ActivityStarted");
	}

	[Fact]
	public void Cannot_start_when_completed()
	{
		var id = Guid.NewGuid();
		var wf = Guid.NewGuid();
		var a = Activity.Create(id, wf, "N", "D");
		a.ClearUncommitted();

		a.Start();
		a.ClearUncommitted();

		a.Complete();
		a.ClearUncommitted();

		Action act = () => a.Start();
		act.Should().Throw<InvalidOperationException>();
	}

	[Fact]
	public void Variables_add_change_remove_work()
	{
		var id = Guid.NewGuid();
		var wf = Guid.NewGuid();
		var a = Activity.Create(id, wf, "N", "D");
		a.ClearUncommitted();

		a.AddVariable("priority", JsonDocument.Parse("\"high\"").RootElement);
		a.ChangeVariable("priority", JsonDocument.Parse("\"critical\"").RootElement);
		a.RemoveVariable("priority");

		var names = a.UncommittedEvents.Select(e => e.GetType().Name).ToList();
		names.Should().ContainInOrder("VariableAdded", "VariableChanged", "VariableRemoved");
	}
}
