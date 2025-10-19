using MediatR;

namespace ActivityTracker.Application.Abstractions.CQRS;

public interface ICommand<out TResponse> : IRequest<TResponse> { }
