using ActivityTracker.Application.Abstractions.EventSourcing;
using ActivityTracker.Application.Abstractions.ReadModel;
using ActivityTracker.Infrastructure.EventStore;
using ActivityTracker.Infrastructure.ReadModel;
using Microsoft.Extensions.DependencyInjection;

namespace ActivityTracker.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services)
	{
		services.AddSingleton<IEventStore, InMemoryEventStore>();

		services.AddSingleton<InMemoryActivityReadStore>();
		services.AddSingleton<IActivityProjection>(sp => sp.GetRequiredService<InMemoryActivityReadStore>());
		services.AddSingleton<IActivityReadRepository>(sp => sp.GetRequiredService<InMemoryActivityReadStore>());

		return services;
	}
}
