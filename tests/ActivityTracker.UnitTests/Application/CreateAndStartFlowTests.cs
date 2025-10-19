using ActivityTracker.Application.Abstractions.EventSourcing;
using ActivityTracker.Application.Abstractions.ReadModel;
using ActivityTracker.Application.Activities.Commands.Create;
using ActivityTracker.Application.Activities.Commands.Start;
using ActivityTracker.Infrastructure.EventStore;
using ActivityTracker.Infrastructure.ReadModel;
using FluentAssertions;

namespace ActivityTracker.UnitTests.Application;

public class CreateAndStartFlowTests
{
	private readonly IEventStore _store = new InMemoryEventStore();
	private readonly InMemoryActivityReadStore _readStore = new();

	private IActivityProjection Projection => _readStore;
	private IActivityReadRepository ReadRepo => _readStore;

	[Fact]
	public async Task Create_then_Start_updates_read_model()
	{
		var id = Guid.NewGuid();
		var wf = Guid.NewGuid();

		var createHandler = new CreateActivityCommandHandler(_store, Projection);
		var startHandler = new StartActivityCommandHandler(_store, Projection);

		await createHandler.Handle(new CreateActivityCommand(id, wf, "Onboarding", "Desc"), default);

		await startHandler.Handle(new StartActivityCommand(id), default);

		var model = await ReadRepo.GetAsync(id, default);

		model.Should().NotBeNull();
		model!.WorkflowId.Should().Be(wf);
		model.Name.Should().Be("Onboarding");
		model.State.Should().Be(ActivityTracker.Domain.Entities.ActivityState.InProgress);
	}
}
