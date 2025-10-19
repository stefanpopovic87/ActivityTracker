using ActivityTracker.Application;
using ActivityTracker.Application.Activities.Commands.Assignee.Remove;
using ActivityTracker.Application.Activities.Commands.Assignee.Set;
using ActivityTracker.Application.Activities.Commands.Cancel;
using ActivityTracker.Application.Activities.Commands.Complete;
using ActivityTracker.Application.Activities.Commands.Create;
using ActivityTracker.Application.Activities.Commands.Start;
using ActivityTracker.Application.Activities.Commands.Variables.Add;
using ActivityTracker.Application.Activities.Commands.Variables.Change;
using ActivityTracker.Application.Activities.Commands.Variables.Remove;
using ActivityTracker.Application.Activities.Queries.Get;
using ActivityTracker.Application.Activities.Queries.GetAll;
using ActivityTracker.Domain.Entities;
using ActivityTracker.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

// Globalni handler
app.UseExceptionHandler(errorApp =>
{
	errorApp.Run(async context =>
	{
		var feature = context.Features.Get<IExceptionHandlerFeature>();
		var ex = feature?.Error;

		var (status, title) = ex switch
		{
			KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
			InvalidOperationException => (StatusCodes.Status409Conflict, "Invalid operation"),
			ArgumentException => (StatusCodes.Status400BadRequest, "Bad request"),
			FormatException => (StatusCodes.Status400BadRequest, "Bad request"),
			JsonException => (StatusCodes.Status400BadRequest, "Invalid JSON"),
			_ => (StatusCodes.Status500InternalServerError, "Unexpected error")
		};

		context.Response.ContentType = "application/problem+json";
		context.Response.StatusCode = status;

		var problem = new
		{
			type = $"https://httpstatuses.io/{status}",
			title,
			status,
			detail = ex?.Message
		};

		await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
	});
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// GetActivity Endpoint
app.MapGet("/activities/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
{
	var result = await mediator.Send(new GetActivityQuery(id), ct);
	return result is null ? Results.NotFound() : Results.Ok(result);
})
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithName("GetActivity")
.WithOpenApi();

// GetActivities Endpoint
app.MapGet("/activities", async (Guid? workflowId, Guid? assigneeId, ActivityState? state, IMediator mediator, CancellationToken ct) =>
{
	var result = await mediator.Send(new GetActivitiesQuery(workflowId, assigneeId, state), ct);
	return Results.Ok(result);
})
.Produces(StatusCodes.Status200OK)
.WithName("GetActivities")
.WithOpenApi();

// CreateActivity Endpoint
app.MapPost("/activities", async (CreateActivityRequest request, IMediator mediator, CancellationToken ct) =>
{
	var id = Guid.NewGuid();

	var command = new CreateActivityCommand(
		id,
		request.WorkflowId,
		request.Name,
		request.Description
	);

	await mediator.Send(command, ct);
	return Results.Created($"/activities/{id}", new { id });
})
.Produces(StatusCodes.Status201Created)
.WithName("CreateActivity")
.WithOpenApi();

// StartActivity Endpoint
app.MapPost("/activities/{id:guid}/start", async (Guid id, IMediator mediator, CancellationToken ct) =>
{
	await mediator.Send(new StartActivityCommand(id), ct);
	return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithName("StartActivity")
.WithOpenApi();

// CompleteActivity Endpoint
app.MapPost("/activities/{id:guid}/complete", async (Guid id, IMediator mediator, CancellationToken ct) =>
{
	await mediator.Send(new CompleteActivityCommand(id), ct);
	return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithName("CompleteActivity")
.WithOpenApi();

// CancelActivity Endpoint
app.MapPost("/activities/{id:guid}/cancel", async (Guid id, IMediator mediator, CancellationToken ct) =>
{
	await mediator.Send(new CancelActivityCommand(id), ct);
	return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithName("CancelActivity")
.WithOpenApi();


// SetAssignee Endpoint
app.MapPut("/activities/{id:guid}/assignee", async (Guid id, SetAssigneeRequest body, IMediator mediator, CancellationToken ct) =>
{
	await mediator.Send(new SetAssigneeCommand(id, body.AssigneeId), ct);
	return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithName("SetAssignee")
.WithOpenApi();

// RemoveAssignee Endpoint
app.MapDelete("/activities/{id:guid}/assignee", async (Guid id, IMediator mediator, CancellationToken ct) =>
{
	await mediator.Send(new RemoveAssigneeCommand(id), ct);
	return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithName("RemoveAssignee")
.WithOpenApi();

// AddVariable Endpoints
app.MapPost("/activities/{id:guid}/variables", async (Guid id, AddVariableRequest body, IMediator mediator, CancellationToken ct) =>
{
	await mediator.Send(new AddVariableCommand(id, body.Key, body.Value), ct);
	return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithName("AddVariable")
.WithOpenApi();

// ChangeVariable Endpoint
app.MapPut("/activities/{id:guid}/variables/{key}", async (Guid id, string key, ChangeVariableRequest body, IMediator mediator, CancellationToken ct) =>
{
	await mediator.Send(new ChangeVariableCommand(id, key, body.Value), ct);
	return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithName("ChangeVariable")
.WithOpenApi();

// RemoveVariable Endpoint
app.MapDelete("/activities/{id:guid}/variables/{key}", async (Guid id, string key, IMediator mediator, CancellationToken ct) =>
{
	await mediator.Send(new RemoveVariableCommand(id, key), ct);
	return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithName("RemoveVariable")
.WithOpenApi();

app.Run();